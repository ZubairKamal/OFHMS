import { Inbox, type LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'
import { cn } from '../../lib/utils'

interface EmptyStateProps {
  title?: string
  description?: string
  icon?: LucideIcon
  /** Optional action element (e.g. a Button). */
  action?: ReactNode
  className?: string
}

/** Centered empty-state block for grids/panels with no data. */
export function EmptyState({
  title = 'Nothing here yet',
  description,
  icon: Icon = Inbox,
  action,
  className,
}: EmptyStateProps) {
  return (
    <div
      className={cn(
        'flex flex-col items-center justify-center gap-2 px-6 py-12 text-center',
        className,
      )}
    >
      <span className="flex h-14 w-14 items-center justify-center rounded-[var(--vp-radius-card)] bg-vp-grad-soft text-vp-blue">
        <Icon className="h-7 w-7" />
      </span>
      <p className="mt-1 text-sm font-bold text-vp-ink">{title}</p>
      {description && <p className="max-w-sm text-[13px] text-vp-muted">{description}</p>}
      {action && <div className="mt-3">{action}</div>}
    </div>
  )
}
