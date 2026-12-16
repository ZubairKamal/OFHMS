import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { cn } from '../../lib/utils'
import { Card } from './card'

interface PanelProps {
  title: string
  /** Optional "View All" link target. */
  viewAllTo?: string
  viewAllLabel?: string
  className?: string
  children: ReactNode
}

/** Card with a title row and optional "View All" link. */
export function Panel({
  title,
  viewAllTo,
  viewAllLabel = 'View All',
  className,
  children,
}: PanelProps) {
  return (
    <Card padded={false} className={cn('overflow-hidden', className)}>
      <div className="flex items-center justify-between border-b border-vp-line px-5 py-3.5">
        <h3 className="text-[15px] font-bold text-vp-ink">{title}</h3>
        {viewAllTo && (
          <Link
            to={viewAllTo}
            className="vp-focus rounded text-xs font-semibold text-vp-blue hover:underline"
          >
            {viewAllLabel}
          </Link>
        )}
      </div>
      <div className="p-5">{children}</div>
    </Card>
  )
}
