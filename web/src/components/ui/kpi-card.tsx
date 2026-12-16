import { ArrowDownRight, ArrowUpRight, type LucideIcon } from 'lucide-react'
import { Area, AreaChart, ResponsiveContainer } from 'recharts'
import type { ReactNode } from 'react'
import { cn } from '../../lib/utils'

export type KpiTone = 'blue' | 'magenta' | 'cyan' | 'purple'

const TONES: Record<KpiTone, { icon: string; deltaUp: string; deltaDown: string }> = {
  blue: {
    icon: 'bg-blue-600/12 text-blue-600',
    deltaUp: 'text-vp-success',
    deltaDown: 'text-vp-danger',
  },
  magenta: {
    icon: 'bg-brand-magenta/12 text-brand-magenta',
    deltaUp: 'text-vp-success',
    deltaDown: 'text-vp-danger',
  },
  cyan: {
    icon: 'bg-brand-cyan/15 text-brand-cyan',
    deltaUp: 'text-vp-success',
    deltaDown: 'text-vp-danger',
  },
  purple: {
    icon: 'bg-brand-purple/12 text-brand-purple',
    deltaUp: 'text-vp-success',
    deltaDown: 'text-vp-danger',
  },
}

interface KpiCardProps {
  icon: LucideIcon
  label: string
  value: ReactNode
  /** Percent change; positive = up (green), negative = down (red). */
  delta?: number
  tone?: KpiTone
  /** Optional sparkline series — rendered as a tiny axis-less chart, bottom-right. */
  spark?: number[]
  className?: string
}

/** Dashboard KPI tile: colored icon square, label, big value, delta below. */
export function KpiCard({
  icon: Icon,
  label,
  value,
  delta,
  tone = 'blue',
  spark,
  className,
}: KpiCardProps) {
  const t = TONES[tone]
  const up = (delta ?? 0) >= 0
  return (
    <div className={cn('vp-card flex items-start gap-4 p-5', className)}>
      <span
        className={cn(
          'flex h-12 w-12 shrink-0 items-center justify-center rounded-[var(--vp-radius-control)]',
          t.icon,
        )}
      >
        <Icon className="h-6 w-6" />
      </span>
      <div className="min-w-0">
        <p className="truncate text-[13px] font-medium text-vp-muted">{label}</p>
        <p className="mt-0.5 text-[26px] font-extrabold leading-tight text-vp-ink">
          {value}
        </p>
        {delta != null && (
          <p
            className={cn(
              'mt-1 flex items-center gap-0.5 text-xs font-bold',
              up ? t.deltaUp : t.deltaDown,
            )}
          >
            {up ? (
              <ArrowUpRight className="h-3.5 w-3.5" />
            ) : (
              <ArrowDownRight className="h-3.5 w-3.5" />
            )}
            {Math.abs(delta).toFixed(1)}%
          </p>
        )}
      </div>
      {spark && spark.length > 1 && (
        <Sparkline data={spark} className="ml-auto self-end" />
      )}
    </div>
  )
}

function Sparkline({ data, className }: { data: number[]; className?: string }) {
  const points = data.map((v, i) => ({ i, v }))
  return (
    <div className={cn('ml-auto h-9 w-20 self-end text-vp-blue', className)} aria-hidden="true">
      <ResponsiveContainer width="100%" height="100%">
        <AreaChart data={points} margin={{ top: 2, right: 0, bottom: 0, left: 0 }}>
          <defs>
            <linearGradient id="kpi-spark-fill" x1="0" y1="0" x2="0" y2="1">
              <stop offset="0%" stopColor="currentColor" stopOpacity="0.35" />
              <stop offset="100%" stopColor="currentColor" stopOpacity="0" />
            </linearGradient>
          </defs>
          <Area
            type="monotone"
            dataKey="v"
            stroke="currentColor"
            strokeWidth={2}
            fill="url(#kpi-spark-fill)"
            isAnimationActive={false}
          />
        </AreaChart>
      </ResponsiveContainer>
    </div>
  )
}
