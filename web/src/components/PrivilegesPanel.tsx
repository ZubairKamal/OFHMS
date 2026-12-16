import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { ColDef } from 'ag-grid-community'
import { useMemo, useState } from 'react'
import { api, type ApiResult } from '../lib/api'
import { Button } from './ui/button'
import { Combo } from './Combo'
import { ConfirmDialog } from './ConfirmDialog'
import { DataGrid } from './DataGrid'

interface PrivilegeRow {
  INUPCODE: number
  INUPVRSN: number
  INOBCODE: number
  VCOBDESC: string
  VCOPCODE: string
  VCOPDESC: string
}

/**
 * Object x operation privilege grid for one user — mirrors the OrderDetail
 * grid in UC/Users.ascx. VCOPCODE is a cumulative op-set string from spYoprnCombo.
 */
export function PrivilegesPanel({
  userId,
  userName,
  serviceId,
}: {
  userId: number | string
  userName?: string
  serviceId?: number | string | null
}) {
  const qc = useQueryClient()
  const [objectCode, setObjectCode] = useState<string | number | null>(null)
  const [operationCode, setOperationCode] = useState<string | number | null>(null)
  const [deleting, setDeleting] = useState<PrivilegeRow | null>(null)
  const [message, setMessage] = useState<{ kind: 'success' | 'error'; text: string } | null>(null)

  const query = useQuery({
    queryKey: ['userPrivileges', userId],
    queryFn: async () => {
      const res = await api.get<ApiResult<{ items: PrivilegeRow[] }>>(
        `/users/${encodeURIComponent(String(userId))}/privileges`,
      )
      return res.data.data?.items ?? []
    },
  })

  const add = useMutation({
    mutationFn: async () => {
      const res = await api.post<ApiResult>(
        `/users/${encodeURIComponent(String(userId))}/privileges`,
        {
          objectCode: Number(objectCode),
          operationCode: String(operationCode),
          serviceId: serviceId == null ? null : Number(serviceId),
        },
      )
      if (!res.data.ok) throw new Error(res.data.message || 'Add failed')
      return res.data
    },
    onSuccess: () => {
      setMessage({ kind: 'success', text: 'Privilege added successfully!' })
      setObjectCode(null)
      setOperationCode(null)
      qc.invalidateQueries({ queryKey: ['userPrivileges', userId] })
    },
    onError: (e) =>
      setMessage({ kind: 'error', text: e instanceof Error ? e.message : 'Add failed' }),
  })

  const remove = useMutation({
    mutationFn: async (row: PrivilegeRow) => {
      const res = await api.delete<ApiResult>(
        `/users/${encodeURIComponent(String(userId))}/privileges/${row.INUPCODE}`,
        { params: { version: row.INUPVRSN } },
      )
      if (!res.data.ok) throw new Error(res.data.message || 'Delete failed')
      return res.data
    },
    onSuccess: () => {
      setMessage({ kind: 'success', text: 'Privilege deleted successfully!' })
      setDeleting(null)
      qc.invalidateQueries({ queryKey: ['userPrivileges', userId] })
    },
    onError: (e) => {
      setMessage({ kind: 'error', text: e instanceof Error ? e.message : 'Delete failed' })
      setDeleting(null)
    },
  })

  const columnDefs = useMemo<ColDef<PrivilegeRow>[]>(
    () => [
      { field: 'INOBCODE', headerName: 'Code', width: 80, cellClass: 'text-slate-400' },
      { field: 'VCOBDESC', headerName: 'Object', flex: 1 },
      { field: 'VCOPCODE', headerName: 'Operation Codes', width: 220 },
      { field: 'VCOPDESC', headerName: 'Privilege', flex: 1 },
      {
        headerName: '',
        width: 60,
        sortable: false,
        filter: false,
        cellRenderer: (p: { data?: PrivilegeRow }) =>
          p.data ? (
            <button
              type="button"
              title="Remove"
              className="text-red-600 hover:text-red-800"
              onClick={() => setDeleting(p.data!)}
            >
              🗑
            </button>
          ) : null,
      },
    ],
    [],
  )

  return (
    <div>
      <div className="mb-3 flex items-center justify-between">
        <h3 className="text-base font-semibold text-navy-950">
          Privileges{userName ? ` — ${userName}` : ''}
        </h3>
        <div className="flex items-end gap-2">
          <div className="w-64">
            <Combo
              lookup="object"
              value={objectCode}
              onChange={setObjectCode}
              placeholder="Object"
            />
          </div>
          <div className="w-72">
            <Combo
              lookup="operation"
              value={operationCode}
              onChange={setOperationCode}
              placeholder="Privilege"
            />
          </div>
          <Button
            size="sm"
            disabled={objectCode == null || operationCode == null || add.isPending}
            onClick={() => add.mutate()}
          >
            Add
          </Button>
        </div>
      </div>

      {message && (
        <p
          className={`mb-2 text-sm ${message.kind === 'success' ? 'text-emerald-700' : 'text-red-600'}`}
        >
          {message.text}
        </p>
      )}

      <DataGrid<PrivilegeRow>
        rowData={query.data ?? []}
        columnDefs={columnDefs}
        loading={query.isLoading}
        height={260}
        emptyMessage="No privileges assigned"
      />

      <ConfirmDialog
        open={!!deleting}
        onOpenChange={(o) => !o && setDeleting(null)}
        title="Remove Privilege"
        message={`Remove ${deleting?.VCOBDESC ?? ''} — ${deleting?.VCOPDESC ?? ''}?`}
        onConfirm={() => deleting && remove.mutate(deleting)}
      />
    </div>
  )
}
