import { zodResolver } from '@hookform/resolvers/zod'
import type { ColDef } from 'ag-grid-community'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import {
  FileText,
  Package,
  Pencil,
  Printer,
  Receipt,
  Search,
  ShoppingCart,
  Trash2,
} from 'lucide-react'
import { useMemo, useState } from 'react'
import { useForm } from 'react-hook-form'
import { useNavigate } from 'react-router-dom'
import { toast } from 'sonner'
import { z } from 'zod'
import { api, ApiError, type ApiResult } from '../lib/api'
import type { MasterDocSpec, DocFieldDef } from '../lib/masterDocs'
import { ActionsCell, fmtDate, pkr, showApiError, StatusCell, type RowActionsCtx } from '../components/CrudPage'
import { CommandBar } from '../components/CommandBar'
import { Combo } from '../components/Combo'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { DataGrid } from '../components/DataGrid'
import { DatePicker } from '../components/DatePicker'
import { FormDialog } from '../components/FormDialog'
import { Field } from '../components/ui/field'
import { Input } from '../components/ui/input'
import { Button } from '../components/ui/button'
import { Pill } from '../components/ui/pill'

type Row = Record<string, unknown>

const HEADER_ICON: Record<string, typeof FileText> = {
  quotation: FileText,
  challan: Package,
  invoice: Receipt,
  porder: ShoppingCart,
}

function buildSchema(fields: DocFieldDef[]) {
  const shape: Record<string, z.ZodTypeAny> = {}
  for (const f of fields) {
    let s: z.ZodTypeAny
    if (f.type === 'lookup') {
      s = z.union([z.string(), z.number()]).nullable().optional()
    } else if (f.type === 'number' || f.type === 'money') {
      s = z.union([z.number(), z.string()]).nullable().optional()
    } else {
      s = z.string().nullable().optional()
    }
    if (f.required) {
      const label = f.label
      s = s.refine((v) => v !== '' && v != null, { message: `${label} is required` })
    }
    shape[f.key] = s
  }
  return z.object(shape)
}

function moneyNum(v: unknown): number {
  const n = Number(v)
  return Number.isFinite(n) ? n : 0
}

export function MasterDocPage({ spec }: { spec: MasterDocSpec }) {
  const qc = useQueryClient()
  const navigate = useNavigate()
  const Icon = HEADER_ICON[spec.id] ?? FileText

  const today = new Date()
  const monthStart = new Date(today.getFullYear(), today.getMonth(), 1)
  const [from, setFrom] = useState(monthStart.toISOString().slice(0, 10))
  const [to, setTo] = useState(today.toISOString().slice(0, 10))
  const [search, setSearch] = useState('')
  const [filtersOn, setFiltersOn] = useState(false)

  const [selected, setSelected] = useState<Row | null>(null)
  const [selectedItem, setSelectedItem] = useState<Row | null>(null)
  const [headerDialog, setHeaderDialog] = useState<null | 'add' | Row>(null)
  const [deletingHeader, setDeletingHeader] = useState<Row | null>(null)
  const [itemDialog, setItemDialog] = useState(false)
  const [deletingItem, setDeletingItem] = useState<Row | null>(null)

  const listKey = ['doc', spec.id, from, to, search]
  const list = useQuery({
    queryKey: listKey,
    queryFn: async () => {
      const res = await api.get<ApiResult<{ items: Row[] }>>(
        `/docs/${spec.id}`,
        { params: { from, to, search } },
      )
      if (!res.data.ok) throw new ApiError(500, res.data.code, res.data.message)
      return res.data.data?.items ?? []
    },
  })

  // Items always key off the document's own PK (invoice items use INICCODE,
  // not the linked challan code used for header edit/delete).
  const itemDocId = selected ? Number(selected[spec.keyField]) : null
  const itemsKey = ['doc-items', spec.id, itemDocId]
  const items = useQuery({
    queryKey: itemsKey,
    queryFn: async () => {
      const res = await api.get<ApiResult<{ items: Row[] }>>(
        `/docs/${spec.id}/${itemDocId}/items`,
      )
      if (!res.data.ok) throw new ApiError(500, res.data.code, res.data.message)
      return res.data.data?.items ?? []
    },
    enabled: itemDocId != null && Number.isFinite(itemDocId),
  })

  const invalidateAll = () => {
    qc.invalidateQueries({ queryKey: ['doc', spec.id] })
    qc.invalidateQueries({ queryKey: itemsKey })
  }

  // ---------- header form ----------
  const headerFields = headerDialog && headerDialog !== 'add'
    ? (spec.editFields ?? spec.fields)
    : spec.fields
  const headerSchema = useMemo(() => buildSchema(headerFields), [headerFields])
  const headerForm = useForm<Record<string, unknown>>({
    resolver: zodResolver(headerSchema),
  })
  const { handleSubmit, reset } = headerForm

  function openAdd() {
    reset(Object.fromEntries(spec.fields.map((f) => [f.key, ''])))
    setHeaderDialog('add')
  }

  function openEdit(row: Row) {
    // For invoice, prefill challan fields from the linked challan row values.
    const vals: Record<string, unknown> = { ...row }
    if (spec.editFields) {
      // Map challan field keys; fall back to invoice row values where shared.
      for (const f of spec.editFields) {
        if (vals[f.key] == null || vals[f.key] === '') vals[f.key] = row[f.key]
      }
    }
    reset(vals)
    setHeaderDialog(row)
  }

  const saveHeader = useMutation({
    mutationFn: async ({ editing, values }: { editing: Row | null; values: Record<string, unknown> }) => {
      const body: Record<string, unknown> = {}
      for (const f of editing ? headerFields : spec.fields) {
        let v = values[f.key]
        if (f.type === 'number' || f.type === 'money') {
          v = v === '' || v == null ? null : Number(v)
        }
        body[f.key] = v
      }
      if (editing) {
        const id = Number(editing[spec.editIdField ?? spec.keyField])
        body[spec.editIdField ?? spec.keyField] = id
        body[spec.editFields ? (spec.editIdField === 'INDCCODE' ? 'INDCVRSN' : spec.versionField) : spec.versionField] =
          editing[spec.versionField]
        await api.put<ApiResult>(`/docs/${spec.id}/${id}`, body)
      } else {
        await api.post<ApiResult>(`/docs/${spec.id}`, body)
      }
    },
    onSuccess: (_d, v) => {
      toast.success(v.editing ? `${spec.title} updated successfully.` : `${spec.title} added successfully.`)
      setHeaderDialog(null)
      invalidateAll()
    },
    onError: (e) => showApiError(e, 'Save failed'),
  })

  const deleteHeader = useMutation({
    mutationFn: async (row: Row) => {
      const id = Number(row[spec.editIdField ?? spec.keyField])
      await api.delete<ApiResult>(`/docs/${spec.id}/${id}`, {
        // This Web API build treats missing action params as no-match (405);
        // always send version, even 0.
        params: { version: Number(row[spec.versionField] ?? 0) },
      })
    },
    onSuccess: () => {
      toast.success(`${spec.title} deleted successfully.`)
      setDeletingHeader(null)
      setSelected(null)
      invalidateAll()
    },
    onError: (e) => showApiError(e, 'Delete failed'),
  })

  // ---------- item form ----------
  const itemSchema = useMemo(() => buildSchema(spec.itemFields), [spec.itemFields])
  const itemForm = useForm<Record<string, unknown>>({ resolver: zodResolver(itemSchema) })
  const { handleSubmit: ihs, reset: ireset } = itemForm

  function openItemDialog() {
    ireset(Object.fromEntries(spec.itemFields.map((f) => [f.key, ''])))
    setItemDialog(true)
  }

  const saveItem = useMutation({
    mutationFn: async (values: Record<string, unknown>) => {
      const body: Record<string, unknown> = {}
      for (const f of spec.itemFields) {
        let v = values[f.key]
        if (f.type === 'number' || f.type === 'money') {
          v = v === '' || v == null ? null : Number(v)
        }
        body[f.key] = v
      }
      await api.post<ApiResult>(`/docs/${spec.id}/${itemDocId}/items`, body)
    },
    onSuccess: () => {
      toast.success('Item added successfully.')
      setItemDialog(false)
      qc.invalidateQueries({ queryKey: itemsKey })
      qc.invalidateQueries({ queryKey: listKey })
    },
    onError: (e) => showApiError(e, 'Save failed'),
  })

  const deleteItem = useMutation({
    mutationFn: async (row: Row) => {
      await api.delete<ApiResult>(
        `/docs/${spec.id}/${itemDocId}/items/${row[spec.itemKeyField]}`,
        { params: { version: Number(row[spec.itemVersionField] ?? 0) } },
      )
    },
    onSuccess: () => {
      toast.success('Item deleted successfully.')
      setDeletingItem(null)
      qc.invalidateQueries({ queryKey: itemsKey })
      qc.invalidateQueries({ queryKey: listKey })
    },
    onError: (e) => showApiError(e, 'Delete failed'),
  })

  // ---------- column defs ----------
  const headerCols = useMemo<ColDef<Row>[]>(() => {
    const cols: ColDef<Row>[] = spec.columns
      .filter((c) => !c.hide)
      .map((c) => {
        const hay = `${c.field} ${c.header}`
        const col: ColDef<Row> = { field: c.field, headerName: c.header, width: c.width, flex: c.flex }
        if (/status|ysdesc/i.test(hay)) col.cellRenderer = StatusCell
        else if (/amt|amnt|total|rate|gst/i.test(hay)) {
          col.valueFormatter = (p) => pkr(p.value)
          col.cellClass = 'ag-right-cell'
        } else if (/date|_dt$|^dt/i.test(c.field)) {
          col.valueFormatter = (p) => fmtDate(p.value)
        }
        return col
      })
    if (cols.length > 0 && !cols[0].pinned) cols[0].pinned = 'left'
    cols.push({
      headerName: '', width: 72, sortable: false, filter: false, resizable: false,
      cellRenderer: ActionsCell,
    })
    return cols
  }, [spec])

  const itemCols = useMemo<ColDef<Row>[]>(() => {
    const cols: ColDef<Row>[] = spec.itemColumns
      .filter((c) => !c.hide)
      .map((c) => {
        const hay = `${c.field} ${c.header}`
        const col: ColDef<Row> = { field: c.field, headerName: c.header, width: c.width, flex: c.flex }
        if (/amt|amnt|rate|total/i.test(hay)) {
          col.valueFormatter = (p) => pkr(p.value)
          col.cellClass = 'ag-right-cell'
        } else if (/qty|qnty/i.test(hay)) {
          col.valueFormatter = (p) => (p.value == null ? '' : Number(p.value).toLocaleString('en-US'))
          col.cellClass = 'ag-right-cell'
        }
        return col
      })
    if (cols.length > 0 && !cols[0].pinned) cols[0].pinned = 'left'
    cols.push({
      headerName: '', width: 56, sortable: false, filter: false, resizable: false,
      cellRenderer: ActionsCell,
    })
    return cols
  }, [spec])

  // ---------- totals ----------
  const itemRows = items.data ?? []
  const subTotal = itemRows.reduce((s, r) => {
    if (spec.itemAmountField && r[spec.itemAmountField] != null)
      return s + moneyNum(r[spec.itemAmountField])
    return s + moneyNum(r[spec.itemQtyField]) * moneyNum(r[spec.itemRateField])
  }, 0)
  const docTotal = selected && spec.totalField ? moneyNum(selected[spec.totalField]) : 0
  const grandTotal = docTotal > 0 ? docTotal : subTotal
  const tax = Math.max(0, grandTotal - subTotal)

  // ---------- shared field renderer ----------
  function renderField(f: DocFieldDef, form: typeof headerForm) {
    const errs = form.formState.errors
    const err = errs[f.key]?.message as string | undefined
    const readOnly = false
    const common = { id: f.key, disabled: readOnly }
    if (f.type === 'lookup') {
      return (
        <Field key={f.key} label={f.label} htmlFor={f.key} required={f.required} error={err}>
          <Combo
            lookup={f.lookup}
            value={(form.watch(f.key) as string | number | null) ?? null}
            onChange={(v) => form.setValue(f.key, v)}
          />
        </Field>
      )
    }
    if (f.type === 'date') {
      return (
        <Field key={f.key} label={f.label} htmlFor={f.key} required={f.required} error={err}>
          <DatePicker
            id={f.key}
            value={form.watch(f.key) ? new Date(String(form.watch(f.key))) : null}
            onChange={(iso) => form.setValue(f.key, iso)}
          />
        </Field>
      )
    }
    return (
      <Field key={f.key} label={f.label} htmlFor={f.key} required={f.required} error={err}>
        <Input
          {...common}
          {...form.register(f.key)}
          type={f.type === 'number' || f.type === 'money' ? 'number' : 'text'}
          step={f.type === 'money' ? '0.01' : undefined}
        />
      </Field>
    )
  }

  const canPrint = !!selected

  return (
    <div>
      <h1 className="mb-4 text-[30px] font-extrabold leading-tight text-vp-ink">
        {spec.title}
      </h1>

      {/* Header grid card */}
      <div className="vp-card p-5">
        <div className="mb-3 flex flex-wrap items-center gap-2">
          <CommandBar
            onAdd={openAdd}
            onRefresh={() => list.refetch()}
            onFilter={() => setFiltersOn((v) => !v)}
            filterActive={filtersOn}
            extra={
              <Button
                size="sm"
                variant="ghost"
                disabled={!canPrint}
                title={canPrint ? 'Print selected record' : 'Select a record to print'}
                onClick={() =>
                  navigate('/reports/PrintInventoryOrder', {
                    state: { recordId: selected?.[spec.keyField] },
                  })
                }
              >
                <Printer className="h-4 w-4" /> Print
              </Button>
            }
          />
          <div className="ml-auto flex flex-wrap items-center gap-2">
            <DatePicker value={from ? new Date(from) : null} onChange={(iso) => iso && setFrom(iso)} placeholder="From" />
            <DatePicker value={to ? new Date(to) : null} onChange={(iso) => iso && setTo(iso)} placeholder="To" />
            <div className="relative w-48">
              <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-vp-muted" />
              <Input
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder={`Search ${spec.title.toLowerCase()}…`}
                aria-label="Search"
                className="h-9 pl-9"
              />
            </div>
          </div>
        </div>

        <DataGrid<Row>
          rowData={list.data ?? []}
          columnDefs={headerCols}
          loading={list.isLoading}
          showFilters={filtersOn}
          height={360}
          onSelectionChanged={(rows) => setSelected(rows[0] ?? null)}
          onRowDoubleClicked={openEdit}
          onGridReady={(api) => {
            api.setGridOption('context', {
              onEdit: openEdit,
              onDelete: setDeletingHeader,
            } satisfies RowActionsCtx)
          }}
          exportCsv
          emptyMessage={`No ${spec.title.toLowerCase()} records in this period`}
        />
      </div>

      {/* Detail panel: summary + items + totals */}
      {selected && (
        <div className="vp-card mt-4 p-5">
          {/* Summary strip */}
          <div className="mb-4 flex flex-wrap items-center gap-x-6 gap-y-2 rounded-[var(--vp-radius-control)] border border-vp-line bg-vp-grid-header/60 px-4 py-3">
            <span className="flex items-center gap-2 text-sm font-semibold text-vp-ink">
              <Icon className="h-4 w-4 text-vp-blue" />
              {String(selected[spec.customerField] ?? '—')}
            </span>
            {spec.refField && (
              <span className="text-sm text-vp-muted">
                {spec.refField === 'VCQTOREF' ? 'Ref' : spec.refField === 'VCDCNMBR' ? 'Challan' : spec.refField === 'VCICNMBR' ? 'Invoice' : 'PO'}:{' '}
                <span className="font-medium text-vp-ink">{String(selected[spec.refField] ?? '—')}</span>
              </span>
            )}
            <span className="text-sm text-vp-muted">
              Date: <span className="font-medium text-vp-ink">{fmtDate(selected[spec.dateField]) || '—'}</span>
            </span>
            {selected[spec.statusField] != null && (
              <Pill tone="info">{String(selected[spec.statusField])}</Pill>
            )}
            <span className="ml-auto flex items-center gap-2">
              {grandTotal > 0 && (
                <span className="text-sm font-bold text-vp-ink">{pkr(grandTotal)}</span>
              )}
              <Button size="sm" variant="ghost" onClick={() => openEdit(selected)}>
                <Pencil className="h-4 w-4" /> Edit
              </Button>
              <Button size="sm" variant="ghost" className="text-vp-danger hover:bg-vp-danger/10" onClick={() => setDeletingHeader(selected)}>
                <Trash2 className="h-4 w-4" /> Delete
              </Button>
            </span>
          </div>

          <div className="grid grid-cols-1 gap-4 xl:grid-cols-[1fr_300px]">
            {/* Items */}
            <div>
              <div className="mb-2 flex items-center gap-2">
                <h2 className="text-[15px] font-bold text-vp-ink">Items</h2>
                <div className="ml-auto">
                  <CommandBar
                    onAdd={itemDocId != null ? openItemDialog : undefined}
                    onRefresh={() => items.refetch()}
                    canFilter={false}
                    extra={
                      <Button
                        size="sm"
                        variant="ghost"
                        disabled={!selectedItem}
                        title={selectedItem ? 'Delete selected item' : 'Select an item first'}
                        onClick={() => selectedItem && setDeletingItem(selectedItem)}
                      >
                        <Trash2 className="h-4 w-4" /> Delete
                      </Button>
                    }
                  />
                </div>
              </div>

              {/* Desktop grid */}
              <div className="hidden md:block">
                <DataGrid<Row>
                  rowData={itemRows}
                  columnDefs={itemCols}
                  loading={items.isLoading}
                  height={300}
                  pageSize={10}
                  onSelectionChanged={(rows) => setSelectedItem(rows[0] ?? null)}
                  onGridReady={(api) => {
                    api.setGridOption('context', {
                      onDelete: setDeletingItem,
                    } satisfies RowActionsCtx)
                  }}
                  emptyMessage="No items yet — use Add Item"
                />
              </div>

              {/* Mobile stacked cards */}
              <div className="space-y-2 md:hidden">
                {items.isLoading && <p className="py-6 text-center text-sm text-vp-muted">Loading…</p>}
                {!items.isLoading && itemRows.length === 0 && (
                  <p className="rounded-[var(--vp-radius-control)] border border-dashed border-vp-line py-6 text-center text-sm text-vp-muted">
                    No items yet
                  </p>
                )}
                {itemRows.map((r) => (
                  <div key={String(r[spec.itemKeyField])} className="rounded-[var(--vp-radius-control)] border border-vp-line bg-white/80 p-3">
                    <div className="flex items-start justify-between gap-2">
                      <p className="text-sm font-semibold text-vp-ink">
                        {String(r[spec.itemNameField ?? 'VCITNAME'] ?? r[spec.itemDescField ?? ''] ?? '—')}
                      </p>
                      <button
                        type="button"
                        aria-label="Delete item"
                        className="rounded-md p-1 text-vp-danger hover:bg-vp-danger/10"
                        onClick={() => setDeletingItem(r)}
                      >
                        <Trash2 className="h-4 w-4" />
                      </button>
                    </div>
                    <div className="mt-1 flex flex-wrap gap-x-4 text-xs text-vp-muted">
                      <span>Qty: {Number(r[spec.itemQtyField] ?? 0).toLocaleString('en-US')}</span>
                      <span>Rate: {pkr(r[spec.itemRateField])}</span>
                      <span className="font-semibold text-vp-ink">
                        {pkr(spec.itemAmountField ? r[spec.itemAmountField] : moneyNum(r[spec.itemQtyField]) * moneyNum(r[spec.itemRateField]))}
                      </span>
                    </div>
                  </div>
                ))}
              </div>
            </div>

            {/* Totals footer card */}
            <div className="vp-card self-start border border-vp-line bg-white/90 p-4">
              <h3 className="mb-3 text-[13px] font-bold uppercase tracking-wide text-vp-muted">Totals</h3>
              <dl className="space-y-2 text-sm">
                <div className="flex justify-between">
                  <dt className="text-vp-muted">Sub Total</dt>
                  <dd className="font-medium text-vp-ink">{pkr(subTotal)}</dd>
                </div>
                <div className="flex justify-between">
                  <dt className="text-vp-muted">Tax / Charges</dt>
                  <dd className="font-medium text-vp-ink">{pkr(tax)}</dd>
                </div>
                <div className="flex justify-between border-t border-vp-line pt-2">
                  <dt className="font-bold text-vp-ink">Grand Total</dt>
                  <dd className="bg-vp-grad bg-clip-text text-base font-extrabold text-transparent">
                    {pkr(grandTotal)}
                  </dd>
                </div>
              </dl>
            </div>
          </div>
        </div>
      )}

      {/* Header add/edit dialog */}
      <FormDialog
        open={!!headerDialog}
        onOpenChange={(o) => !o && setHeaderDialog(null)}
        title={headerDialog === 'add' ? `Add ${spec.title}` : `Edit ${spec.title}`}
        submitLabel={headerDialog === 'add' ? 'Insert' : 'Update'}
        submitting={saveHeader.isPending}
        onSubmit={handleSubmit((values) =>
          saveHeader.mutate({ editing: headerDialog === 'add' ? null : (headerDialog as Row), values }),
        )}
        wide
      >
        <form
          onSubmit={handleSubmit((values) =>
            saveHeader.mutate({ editing: headerDialog === 'add' ? null : (headerDialog as Row), values }),
          )}
          className="grid grid-cols-1 gap-4 sm:grid-cols-2"
        >
          {headerFields.map((f) => renderField(f, headerForm))}
        </form>
      </FormDialog>

      {/* Item add dialog */}
      <FormDialog
        open={itemDialog}
        onOpenChange={setItemDialog}
        title="Add Item"
        submitLabel="Add"
        submitting={saveItem.isPending}
        onSubmit={ihs((values) => saveItem.mutate(values))}
      >
        <form onSubmit={ihs((values) => saveItem.mutate(values))} className="grid grid-cols-1 gap-4 sm:grid-cols-2">
          {spec.itemFields.map((f) => renderField(f, itemForm))}
        </form>
      </FormDialog>

      {/* Delete header confirm */}
      <ConfirmDialog
        open={!!deletingHeader}
        onOpenChange={(o) => !o && setDeletingHeader(null)}
        title={`Delete ${spec.title}`}
        message={
          deletingHeader
            ? `Are you sure you want to delete "${String(deletingHeader[spec.refField ?? spec.customerField] ?? deletingHeader[spec.keyField] ?? '')}"? This action cannot be undone.`
            : ''
        }
        confirmLabel="Delete"
        cancelLabel="Cancel"
        onConfirm={() => deletingHeader && deleteHeader.mutate(deletingHeader)}
      />

      {/* Delete item confirm */}
      <ConfirmDialog
        open={!!deletingItem}
        onOpenChange={(o) => !o && setDeletingItem(null)}
        title="Delete Item"
        message={
          deletingItem
            ? `Are you sure you want to delete "${String(deletingItem[spec.itemNameField ?? 'VCITNAME'] ?? deletingItem[spec.itemKeyField] ?? '')}"?`
            : ''
        }
        confirmLabel="Delete"
        cancelLabel="Cancel"
        onConfirm={() => deletingItem && deleteItem.mutate(deletingItem)}
      />
    </div>
  )
}
