import { AllCommunityModule, ModuleRegistry, themeQuartz } from 'ag-grid-community'
import { AgGridReact } from 'ag-grid-react'
import type {
  ColDef,
  GridApi,
  GridReadyEvent,
  RowDoubleClickedEvent,
  SelectionChangedEvent,
} from 'ag-grid-community'
import { Inbox, type LucideIcon } from 'lucide-react'
import { useEffect, useRef, type ReactNode } from 'react'
import { Button } from './ui/button'
import { EmptyState } from './ui/empty-state'
import { cn } from '../lib/utils'

ModuleRegistry.registerModules([AllCommunityModule])

export interface DataGridProps<T extends object> {
  rowData: T[]
  columnDefs: ColDef<T>[]
  loading?: boolean
  /** Extra classes for the grid wrapper. */
  className?: string
  pageSize?: number
  pageSizeOptions?: number[]
  height?: number | string
  /** Floating column filters under the header. */
  showFilters?: boolean
  /** Single row selection. */
  rowSelection?: 'single' | 'multiple'
  onSelectionChanged?: (rows: T[]) => void
  onRowDoubleClicked?: (row: T) => void
  onGridReady?: (api: GridApi<T>) => void
  /** Toolbar slot rendered above the grid (e.g. CommandBar). */
  toolbar?: ReactNode
  /** Show a CSV export button in the toolbar. */
  exportCsv?: boolean
  /** Shown when rowData is empty and not loading. */
  emptyMessage?: string
  /** Optional empty-state action (e.g. "Add"). */
  emptyActionLabel?: string
  onEmptyAction?: () => void
  emptyIcon?: LucideIcon
}

export function DataGrid<T extends object>({
  rowData,
  columnDefs,
  loading = false,
  className,
  pageSize = 20,
  pageSizeOptions = [10, 20, 50, 100],
  height = 480,
  showFilters = false,
  rowSelection = 'single',
  onSelectionChanged,
  onRowDoubleClicked,
  onGridReady,
  toolbar,
  exportCsv = false,
  emptyMessage = 'No records found',
  emptyActionLabel,
  onEmptyAction,
  emptyIcon,
}: DataGridProps<T>) {
  const apiRef = useRef<GridApi<T> | null>(null)
  const defsRef = useRef(columnDefs)
  useEffect(() => {
    defsRef.current = columnDefs
  }, [columnDefs])

  // Parent owns the filter toggle state via the `showFilters` prop.
  useEffect(() => {
    apiRef.current?.setGridOption(
      'columnDefs',
      defsRef.current.map((d) => ({ ...d, floatingFilter: showFilters })),
    )
  }, [showFilters])

  const effectiveFilters = showFilters

  function handleReady(e: GridReadyEvent<T>) {
    apiRef.current = e.api
    onGridReady?.(e.api)
  }

  function handleSelection(e: SelectionChangedEvent<T>) {
    onSelectionChanged?.(e.api.getSelectedRows())
  }

  function handleDoubleClick(e: RowDoubleClickedEvent<T>) {
    if (e.data) onRowDoubleClicked?.(e.data)
  }

  function exportCsvFile() {
    apiRef.current?.exportDataAsCsv({ fileName: 'export.csv' })
  }

  const isEmpty = !loading && rowData.length === 0

  return (
    <div className={cn('flex flex-col', className)}>
      {(toolbar || exportCsv) && (
        <div className="mb-3 flex flex-wrap items-center gap-2">
          {toolbar}
          {exportCsv && (
            <Button variant="ghost" size="sm" onClick={exportCsvFile}>
              Export CSV
            </Button>
          )}
        </div>
      )}
      <div className="relative" style={{ height }}>
        <div className="ag-theme-quartz vp-grid h-full w-full overflow-hidden rounded-[var(--vp-radius-grid)] border border-vp-line shadow-card">
          <AgGridReact<T>
            rowData={rowData}
            columnDefs={columnDefs}
            theme={themeQuartz}
            defaultColDef={{
              sortable: true,
              resizable: true,
              filter: effectiveFilters,
              floatingFilter: effectiveFilters,
            }}
            pagination
            paginationPageSize={pageSize}
            paginationPageSizeSelector={pageSizeOptions}
            suppressPaginationPanel={false}
            suppressMenuHide={true}
            enableCellTextSelection
            rowSelection={rowSelection}
            onGridReady={handleReady}
            onSelectionChanged={handleSelection}
            onRowDoubleClicked={handleDoubleClick}
            overlayNoRowsTemplate={emptyMessage}
            localeText={{
              page: 'Page',
              to: 'to',
              of: 'of',
              next: 'Next',
              previous: 'Previous',
            }}
          />
        </div>

        {/* Loading skeleton overlay */}
        {loading && (
          <div className="absolute inset-0 z-10 overflow-hidden rounded-[var(--vp-radius-grid)] bg-white/70 backdrop-blur-[1px]">
            <div className="space-y-2 p-4">
              {Array.from({ length: 8 }).map((_, i) => (
                <div
                  key={i}
                  className="h-[34px] animate-pulse rounded-md bg-vp-line/70"
                  style={{ animationDelay: `${i * 60}ms` }}
                />
              ))}
            </div>
          </div>
        )}

        {/* Empty state overlay */}
        {isEmpty && (
          <div className="absolute inset-0 z-10 flex items-center justify-center rounded-[var(--vp-radius-grid)] bg-white/60">
            <EmptyState
              icon={emptyIcon ?? Inbox}
              title="No records yet"
              description={emptyMessage}
              action={
                onEmptyAction && emptyActionLabel ? (
                  <Button size="sm" onClick={onEmptyAction}>
                    {emptyActionLabel}
                  </Button>
                ) : undefined
              }
            />
          </div>
        )}
      </div>
    </div>
  )
}
