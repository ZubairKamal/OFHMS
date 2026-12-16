import type { ReactNode } from 'react'
import { cn } from '../../lib/utils'

export type PillTone = 'ok' | 'warn' | 'bad' | 'info' | 'neutral'

interface PillProps {
  tone?: PillTone
  children: ReactNode
  className?: string
}

const TONES: Record<PillTone, string> = {
  ok: 'vp-pill ok',
  warn: 'vp-pill warn',
  bad: 'vp-pill bad',
  info: 'vp-pill info',
  neutral: 'vp-pill border border-vp-line bg-white/70 text-vp-muted',
}

/** Status pill — ok/warn/bad/info map to the theme status colors. */
export function Pill({ tone = 'neutral', children, className }: PillProps) {
  return <span className={cn(TONES[tone], className)}>{children}</span>
}
