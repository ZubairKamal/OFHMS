import { zodResolver } from '@hookform/resolvers/zod'
import type { ColDef, ICellRendererParams } from 'ag-grid-community'
import { Pencil, Search, Trash2 } from 'lucide-react'
import { useMemo, useState, type ReactNode } from 'react'
import { useForm } from 'react-hook-form'
import { toast } from 'sonner'
import { z } from 'zod'
import { CommandBar } from './CommandBar'
import { ConfirmDialog } from './ConfirmDialog'
import { DataGrid } from './DataGrid'
import { DatePicker } from './DatePicker'
import { Combo } from './Combo'
import { FormDialog } from './FormDialog'
import { ApiError } from '../lib/api'
import { Field } from './ui/field'
import { Input } from './ui/input'
import { useCrud } from '../hooks/useCrud'
import { cn } from '../lib/utils'

export type FieldType =
  | 'text'
  | 'number'
  | 'money'
  | 'date'
  | 'lookup'
  | 'checkbox'
  | 'hidden'
  | 'password'

export interface FieldDef {
  /** Property name on the row object (matches API column). */
  name: string
  label: string
  type: FieldType
  required?: boolean
  maxLength?: number
  /** For type 'lookup': the /api/lookups/{name} key. */
  lookup?: string
  /** Read-only when editing an existing row (e.g. generated code). */
  readOnlyOnEdit?: boolean
  /** Always read-only (e.g. server-generated code shown for reference). */
  readOnly?: boolean
  /** Render in the dialog but not as a grid column. */
  hideInGrid?: boolean
  /** Include in the submit body (default true). Set false for confirm-only fields. */
  submit?: boolean
  /** Grid column width hint. */
  width?: number
}

export interface CrudColumn {
  field: string
  header: string
  hide?: boolean
  width?: number
  flex?: number
  /** Extra CSS class on cells (e.g. grey read-only code). */
  cellClass?: string
}

export interface CrudPermissions {
  add?: boolean
  edit?: boolean
  delete?: boolean
}

/** Legacy-style success messages; receive submitted values / row. */
export interface CrudMessages {
  added?: (ctx: { newId?: number | null; values: Record<string, unknown> }) => string
  updated?: (values: Record<string, unknown>) => string
  deleted?: (row: Record<string, unknown>) => string
}

export interface CrudPageConfig {
  title: string
  endpoint: string
  keyField: string
  versionField?: string
  columns: CrudColumn[]
  fields: FieldDef[]
  permissions?: CrudPermissions
  messages?: CrudMessages
  /** Extra form validation; return an error message string or null. */
  validate?: (values: Record<string, unknown>) => string | null
  /** Detail panel rendered below the grid for the selected row (master/detail). */
  detail?: (row: Row) => ReactNode
}

type Row = Record<string, unknown>

// ---------- cell renderers ----------

export function StatusCell(params: ICellRendererParams<Row>) {
  const text = params.value == null ? '' : String(params.value)
  if (!text) return <span className="text-slate-300">—</span>
  const tone = /active|open|ok|enable|yes|posted|complet|success|approved/i.test(text)
    ? 'ok'
    : /in-?active|disabled|closed|reject|fail|cancel|blocked/i.test(text)
      ? 'bad'
      : /pending|review|hold|wait|draft|new/i.test(text)
        ? 'warn'
        : 'info'
  return <span className={`vp-pill ${tone}`}>{text}</span>
}

const MONEY_RE =
  /amount|total|balance|value|price|rate|salary|cost|due|paid|receivable|payable|amt|fine|discount/i
const DATE_RE = /date|_dt$|_on$|_at$|^dt/i
const STATUS_RE = /status|ysdesc|state/i

export function pkr(v: unknown): string {
  const n = Number(v)
  if (v == null || v === '' || !Number.isFinite(n)) return ''
  return `Rs ${n.toLocaleString('en-US', { maximumFractionDigits: 2 })}`
}

export function fmtDate(v: unknown): string {
  if (v == null || v === '') return ''
  const d = v instanceof Date ? v : new Date(String(v))
  if (Number.isNaN(d.getTime())) return String(v)
  const dd = String(d.getDate()).padStart(2, '0')
  const mm = String(d.getMonth() + 1).padStart(2, '0')
  return `${dd}-${mm}-${d.getFullYear()}`
}

export interface RowActionsCtx {
  onEdit?: (r: Row) => void
  onDelete?: (r: Row) => void
}

export function ActionsCell(params: ICellRendererParams<Row, unknown, RowActionsCtx>) {
  const row = params.data
  const ctx = params.context
  if (!row) return null
  return (
    <span className="row-actions flex items-center gap-1">
      {ctx?.onEdit && (
        <button
          type="button"
          title="Edit"
          aria-label="Edit row"
          className="rounded-md p-1 text-vp-blue transition-colors hover:bg-vp-blue/10"
          onClick={() => ctx.onEdit!(row)}
        >
          <Pencil className="h-4 w-4" />
        </button>
      )}
      {ctx?.onDelete && (
        <button
          type="button"
          title="Delete"
          aria-label="Delete row"
          className="rounded-md p-1 text-vp-danger transition-colors hover:bg-vp-danger/10"
          onClick={() => ctx.onDelete!(row)}
        >
          <Trash2 className="h-4 w-4" />
        </button>
      )}
    </span>
  )
}

// ---------- form schema (unchanged) ----------

function buildSchema(fields: FieldDef[]) {
  const shape: Record<string, z.ZodTypeAny> = {}
  for (const f of fields) {
    if (f.type === 'hidden') continue
    let s: z.ZodTypeAny
    if (f.type === 'checkbox') {
      s = z.boolean().optional()
    } else if (f.type === 'lookup') {
      s = z
        .union([z.string(), z.number()])
        .nullable()
        .optional()
    } else if (f.type === 'number' || f.type === 'money') {
      s = z.union([z.number(), z.string()]).nullable().optional()
    } else {
      let str = z.string()
      if (f.maxLength) str = str.max(f.maxLength, `${f.label} max ${f.maxLength} chars`)
      s = str.optional().nullable()
    }
    if (f.required && f.type !== 'checkbox') {
      const label = f.label
      s = s.refine((v) => v !== '' && v != null, { message: `${label} is required` })
    }
    shape[f.name] = s
  }
  return z.object(shape)
}

/** Best display name for a row: first non-key text column, else the key. */
function recordName(row: Row, config: CrudPageConfig): string {
  const nameCol = config.columns.find(
    (c) => !c.hide && c.field !== config.keyField && !/code|id|vrsn/i.test(c.field),
  )
  const v = nameCol ? row[nameCol.field] : row[config.keyField]
  return v == null || v === '' ? String(row[config.keyField] ?? '') : String(v)
}

export function showApiError(e: unknown, fallback: string) {
  if (e instanceof ApiError && e.code === 2003) {
    // Concurrency: keep this one on screen until the user acts.
    toast.warning('This record was changed by someone else. Refresh and try again.', {
      duration: Infinity,
    })
  } else {
    toast.error(e instanceof Error ? e.message : fallback)
  }
}

export function CrudPage({ config }: { config: CrudPageConfig }) {
  const perm = { add: true, edit: true, delete: true, ...config.permissions }
  const crud = useCrud<Row>({
    endpoint: config.endpoint,
    keyField: config.keyField,
    versionField: config.versionField,
  })

  const [dialogOpen, setDialogOpen] = useState(false)
  const [editing, setEditing] = useState<Row | null>(null)
  const [deleting, setDeleting] = useState<Row | null>(null)
  const [selected, setSelected] = useState<Row | null>(null)
  const [filtersOn, setFiltersOn] = useState(false)
  const [quick, setQuick] = useState('')

  const schema = useMemo(() => buildSchema(config.fields), [config.fields])
  const {
    register,
    handleSubmit,
    reset,
    setValue,
    watch,
    formState: { errors },
  } = useForm<Record<string, unknown>>({ resolver: zodResolver(schema) })

  // Client-side quick search across all visible column values.
  const visibleRows = useMemo(() => {
    const q = quick.trim().toLowerCase()
    if (!q) return crud.rows
    return crud.rows.filter((row) =>
      Object.values(row).some((v) => String(v ?? '').toLowerCase().includes(q)),
    )
  }, [crud.rows, quick])

  const columnDefs = useMemo<ColDef<Row>[]>(() => {
    const cols: ColDef<Row>[] = config.columns.map((c) => {
      const col: ColDef<Row> = {
        field: c.field,
        headerName: c.header,
        hide: c.hide,
        width: c.width,
        flex: c.flex,
        cellClass: c.cellClass,
      }
      const hay = `${c.field} ${c.header}`
      if (STATUS_RE.test(hay)) {
        col.cellRenderer = StatusCell
      } else if (MONEY_RE.test(hay)) {
        col.valueFormatter = (p) => pkr(p.value)
        col.cellClass = cn(c.cellClass, 'ag-right-cell')
      } else if (DATE_RE.test(hay)) {
        col.valueFormatter = (p) => fmtDate(p.value)
      }
      return col
    })
    // Sticky first column on narrow screens (grid scrolls horizontally)
    if (cols.length > 0 && !cols[0].pinned) cols[0].pinned = 'left'
    if (perm.edit || perm.delete) {
      cols.push({
        headerName: '',
        width: 72,
        sortable: false,
        filter: false,
        resizable: false,
        cellRenderer: ActionsCell,
      })
    }
    return cols
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [config.columns, perm.edit, perm.delete])

  function openAdd() {
    setEditing(null)
    const init: Record<string, unknown> = {}
    for (const f of config.fields) init[f.name] = f.type === 'checkbox' ? false : ''
    reset(init)
    setDialogOpen(true)
  }

  function openEdit(row: Row) {
    setEditing(row)
    reset({ ...row })
    setDialogOpen(true)
  }

  async function onSubmit(values: Record<string, unknown>) {
    const customError = config.validate?.(values)
    if (customError) {
      toast.error(customError)
      return
    }
    try {
      // coerce types
      const body: Record<string, unknown> = {}
      for (const f of config.fields) {
        if (f.submit === false) continue
        // Hidden fields (e.g. version/row-version) come from the loaded row.
        let v = f.type === 'hidden' ? editing?.[f.name] ?? values[f.name] : values[f.name]
        if (f.type === 'number' || f.type === 'money') {
          v = v === '' || v == null ? null : Number(v)
        }
        body[f.name] = v
      }
      const submitted = { ...body, [config.keyField]: editing?.[config.keyField] }
      if (editing) {
        await crud.update(submitted)
        toast.success(
          config.messages?.updated?.(submitted) ??
            `${config.title} updated successfully.`,
        )
      } else {
        const res = await crud.create(body)
        const newId = (res as { newId?: number | null }).newId
        toast.success(
          config.messages?.added?.({ newId, values: body }) ??
            `${config.title} added successfully${newId ? ` (ID ${newId})` : ''}.`,
        )
      }
      setDialogOpen(false)
    } catch (e) {
      showApiError(e, 'Save failed')
    }
  }

  async function onDelete() {
    if (!deleting) return
    try {
      await crud.remove(deleting)
      toast.success(
        config.messages?.deleted?.(deleting) ??
          `${config.title} deleted successfully.`,
      )
    } catch (e) {
      showApiError(e, 'Delete failed')
    } finally {
      setDeleting(null)
    }
  }

  function renderField(f: FieldDef) {
    const err = errors[f.name]?.message as string | undefined
    const readOnly = !!editing ? !!f.readOnlyOnEdit || !!f.readOnly : !!f.readOnly
    const common = {
      id: f.name,
      disabled: readOnly,
      className: cn(readOnly && 'bg-slate-100'),
    }

    if (f.type === 'hidden') return null

    if (f.type === 'checkbox') {
      return (
        <label key={f.name} className="flex items-center gap-2 text-sm">
          <input
            type="checkbox"
            checked={!!watch(f.name)}
            onChange={(e) => setValue(f.name, e.target.checked)}
          />
          {f.label}
        </label>
      )
    }

    if (f.type === 'lookup') {
      return (
        <Field key={f.name} label={f.label} htmlFor={f.name} required={f.required} error={err}>
          <Combo
            lookup={f.lookup}
            value={(watch(f.name) as string | number | null) ?? null}
            onChange={(v) => setValue(f.name, v)}
            isDisabled={readOnly}
          />
        </Field>
      )
    }

    if (f.type === 'date') {
      return (
        <Field key={f.name} label={f.label} htmlFor={f.name} required={f.required} error={err}>
          <DatePicker
            id={f.name}
            value={watch(f.name) ? new Date(String(watch(f.name))) : null}
            onChange={(iso) => setValue(f.name, iso)}
            disabled={readOnly}
          />
        </Field>
      )
    }

    return (
      <Field key={f.name} label={f.label} htmlFor={f.name} required={f.required} error={err}>
        <Input
          {...common}
          {...register(f.name)}
          type={
            f.type === 'number' || f.type === 'money'
              ? 'number'
              : f.type === 'password'
                ? 'password'
                : 'text'
          }
          step={f.type === 'money' ? '0.01' : undefined}
          maxLength={f.maxLength}
        />
      </Field>
    )
  }

  return (
    <div>
      <h1 className="mb-4 text-[30px] font-extrabold leading-tight text-vp-ink">
        {config.title}
      </h1>

      <div className="vp-card p-5">
        {/* Command bar + quick search */}
        <div className="mb-3 flex flex-wrap items-center gap-2">
          <CommandBar
            onAdd={perm.add ? openAdd : undefined}
            onRefresh={() => crud.refetch()}
            onFilter={() => setFiltersOn((v) => !v)}
            filterActive={filtersOn}
          />
          <div className="relative ml-auto w-full sm:w-64">
            <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-vp-muted" />
            <Input
              value={quick}
              onChange={(e) => setQuick(e.target.value)}
              placeholder={`Search ${config.title.toLowerCase()}…`}
              aria-label="Quick search"
              className="h-9 pl-9"
            />
          </div>
        </div>

        <DataGrid<Row>
          rowData={visibleRows}
          columnDefs={columnDefs}
          loading={crud.isLoading}
          showFilters={filtersOn}
          onRowDoubleClicked={perm.edit ? openEdit : undefined}
          onSelectionChanged={(rows) => setSelected(rows[0] ?? null)}
          onGridReady={(api) => {
            api.setGridOption('context', {
              onEdit: perm.edit ? openEdit : undefined,
              onDelete: perm.delete ? setDeleting : undefined,
            } satisfies RowActionsCtx)
          }}
          exportCsv
          emptyMessage={`No ${config.title.toLowerCase()} records yet`}
          emptyActionLabel={perm.add ? 'Add' : undefined}
          onEmptyAction={perm.add ? openAdd : undefined}
        />

        {config.detail && selected && (
          <div className="mt-4 rounded-[var(--vp-radius-card)] border border-vp-line bg-white/70 p-4 shadow-sm backdrop-blur">
            {config.detail(selected)}
          </div>
        )}
      </div>

      <FormDialog
        open={dialogOpen}
        onOpenChange={setDialogOpen}
        title={editing ? `Edit ${config.title}` : `Add ${config.title}`}
        submitLabel={editing ? 'Update' : 'Insert'}
        submitting={crud.isCreating || crud.isUpdating}
        onSubmit={handleSubmit(onSubmit)}
        wide
      >
        <form
          onSubmit={handleSubmit(onSubmit)}
          className="grid grid-cols-1 gap-4 sm:grid-cols-2"
        >
          {config.fields.map(renderField)}
        </form>
      </FormDialog>

      <ConfirmDialog
        open={!!deleting}
        onOpenChange={(o) => !o && setDeleting(null)}
        title={`Delete ${config.title}`}
        message={
          deleting
            ? `Are you sure you want to delete "${recordName(deleting, config)}"? This action cannot be undone.`
            : ''
        }
        confirmLabel="Delete"
        cancelLabel="Cancel"
        onConfirm={onDelete}
      />
    </div>
  )
}
