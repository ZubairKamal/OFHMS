import type { ReactNode } from 'react'
import type { ColDef } from 'ag-grid-community'
import { Button } from './ui/button'
import { DataGrid } from './DataGrid'
import { Plus, Trash2, X } from 'lucide-react'

export interface ItemsPanelProps<T extends object> {
  /** Selected master row; panel hidden when null. */
  master: T | null
  masterTitle?: string
  columns: ColDef<T>[]
  rowData: T[]
  loading?: boolean
  onAdd?: () => void
  onDelete?: (row: T) => void
  onClose?: () => void
  /** Optional extra toolbar content. */
  toolbarExtra?: ReactNode
}

/**
 * Master/detail panel: pick a header row in the master grid and its items
 * render here with Add/Delete. Used by Phase C composite pages (e.g. Items).
 * AG Grid master/detail is Enterprise-only, so this is a side/below panel.
 */
export function ItemsPanel<T extends object>({
  master,
  masterTitle,
  columns,
  rowData,
  loading,
  onAdd,
  onDelete,
  onClose,
  toolbarExtra,
}: ItemsPanelProps<T>) {
  if (!master) return null

  const cols: ColDef<T>[] = [...columns]
  if (onDelete) {
    cols.push({
      headerName: '',
      width: 60,
      sortable: false,
      filter: false,
      cellRenderer: (p: { data?: T }) =>
        p.data ? (
          <button
            type="button"
            title="Delete item"
            className="text-red-600 hover:text-red-800"
            onClick={() => onDelete(p.data as T)}
          >
            <Trash2 className="h-4 w-4" />
          </button>
        ) : null,
    })
  }

  return (
    <div className="rounded-lg border border-blue-200 bg-blue-50/40 p-4">
      <div className="mb-3 flex items-center justify-between">
        <div className="text-sm font-semibold text-navy-950">
          Items{masterTitle ? ` — ${masterTitle}` : ''}
        </div>
        <div className="flex items-center gap-2">
          {toolbarExtra}
          {onAdd && (
            <Button size="sm" variant="outline" onClick={onAdd}>
              <Plus className="h-4 w-4" /> Add Item
            </Button>
          )}
          {onClose && (
            <Button size="sm" variant="ghost" onClick={onClose}>
              <X className="h-4 w-4" />
            </Button>
          )}
        </div>
      </div>
      <DataGrid<T>
        rowData={rowData}
        columnDefs={cols}
        loading={loading}
        height={260}
        pageSize={10}
      />
    </div>
  )
}
