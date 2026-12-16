import { Filter, Plus, RefreshCw } from 'lucide-react'
import { Button } from './ui/button'
import { cn } from '../lib/utils'

export interface CommandBarProps {
  onAdd?: () => void
  onRefresh?: () => void
  onFilter?: () => void
  filterActive?: boolean
  canAdd?: boolean
  canRefresh?: boolean
  canFilter?: boolean
  extra?: React.ReactNode
}

/** Replicates the legacy grid command row: Add / Refresh / Filter. */
export function CommandBar({
  onAdd,
  onRefresh,
  onFilter,
  filterActive,
  canAdd = true,
  canRefresh = true,
  canFilter = true,
  extra,
}: CommandBarProps) {
  return (
    <div className="flex items-center gap-2">
      {onAdd && canAdd && (
        <Button size="sm" onClick={onAdd}>
          <Plus className="h-4 w-4" /> Add
        </Button>
      )}
      {onRefresh && canRefresh && (
        <Button size="sm" variant="ghost" onClick={onRefresh}>
          <RefreshCw className="h-4 w-4" /> Refresh
        </Button>
      )}
      {onFilter && canFilter && (
        <Button
          size="sm"
          variant={filterActive ? 'default' : 'ghost'}
          onClick={onFilter}
        >
          <Filter className={cn('h-4 w-4')} /> Filter
        </Button>
      )}
      {extra}
    </div>
  )
}
