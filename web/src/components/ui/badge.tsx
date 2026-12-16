import type { ReactNode } from 'react'
import { cn } from '../../lib/utils'

interface BadgeProps {
  children: ReactNode
  /** 'brand' = gradient tint, 'muted' = neutral. */
  tone?: 'brand' | 'muted'
  className?: string
}

/** Small count/tag badge (e.g. notification count, module tag). */
export function Badge({ children, tone = 'muted', className }: BadgeProps) {
  return (
    <span
      className={cn(
        'inline-flex h-5 min-w-5 items-center justify-center rounded-[var(--vp-radius-pill)] px-1.5 text-[10px] font-bold leading-none',
        tone === 'brand'
          ? 'bg-vp-grad text-white'
          : 'bg-vp-navy/10 text-vp-navy',
        className,
      )}
    >
      {children}
    </span>
  )
}
