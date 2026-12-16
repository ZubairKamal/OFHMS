import { useQuery } from '@tanstack/react-query'
import {
  Area,
  AreaChart,
  CartesianGrid,
  Cell,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import {
  Banknote,
  CheckCircle2,
  DollarSign,
  Download,
  Factory,
  FileText,
  Landmark,
  Package,
  PieChart as PieChartIcon,
  ShoppingCart,
  TrendingUp,
  Users,
  Wallet,
  type LucideIcon,
} from 'lucide-react'
import { motion } from 'framer-motion'
import { useEffect, useMemo, useState } from 'react'
import { api, type ApiResult } from '../lib/api'
import { Badge } from '../components/ui/badge'
import { Button } from '../components/ui/button'
import { EmptyState } from '../components/ui/empty-state'
import { KpiCard, type KpiTone } from '../components/ui/kpi-card'
import { Panel } from '../components/ui/panel'
import { Select } from '../components/ui/select'
import { cn } from '../lib/utils'

type Period = 'this-month' | 'last-month' | 'this-year'

interface DashRow {
  CODE?: number | string | null
  PARTICULARS?: string | null
  AMOUNT?: string | number | null
}

interface DashboardData {
  info: string | null
  income: number | null
  expense: number | null
  difference: number | null
  salaries: number | null
  receivable: number | null
  payable: number | null
  customerBalances: { name: string; amount: number }[]
}

function parseAmount(v: unknown): number | null {
  if (v == null) return null
  const n = parseFloat(String(v).replace(/[,\s]/g, ''))
  return Number.isFinite(n) ? n : null
}

/** Map the spDashboard CODE|PARTICULARS|AMOUNT rows into widget data. */
function parseRows(rows: DashRow[] | undefined): DashboardData {
  const d: DashboardData = {
    info: null,
    income: null,
    expense: null,
    difference: null,
    salaries: null,
    receivable: null,
    payable: null,
    customerBalances: [],
  }
  if (!rows) return d

  let inBalances = false
  for (const r of rows) {
    const p = (r.PARTICULARS ?? '').trim()
    const up = p.toUpperCase()
    const amt = parseAmount(r.AMOUNT)

    if (up.startsWith('FROM:')) {
      d.info = p
      continue
    }
    if (up.includes('UV CUSTOMER BALANCES')) {
      inBalances = true
      continue
    }
    if (inBalances) {
      if (up === 'TOTAL' || up === '') {
        if (up === 'TOTAL') inBalances = false
        continue
      }
      if (amt != null) d.customerBalances.push({ name: p, amount: amt })
      continue
    }
    if (up === 'INCOME') d.income = amt
    else if (up === 'EXPENSE') d.expense = amt
    else if (up === 'DIFFERENCE') d.difference = amt
    else if (up === 'TOTAL SALARIES') d.salaries = amt
    else if (up === 'RECEIVABLE') d.receivable = amt
    else if (up === 'PAYABLE') d.payable = amt
  }
  return d
}

const pkr = (n: number | null | undefined) =>
  n == null ? '—' : `Rs ${Math.round(n).toLocaleString('en-US')}`

/** Count a number up once over `dur` ms (skipped under reduced motion). */
function useCountUp(target: number | null, dur = 600): number {
  const [value, setValue] = useState(0)
  const reduce =
    typeof window !== 'undefined' &&
    window.matchMedia?.('(prefers-reduced-motion: reduce)').matches
  useEffect(() => {
    if (target == null) {
      setValue(0)
      return
    }
    if (reduce) {
      setValue(target)
      return
    }
    const start = performance.now()
    let raf = 0
    const tick = (t: number) => {
      const p = Math.min(1, (t - start) / dur)
      const eased = 1 - Math.pow(1 - p, 3)
      setValue(target * eased)
      if (p < 1) raf = requestAnimationFrame(tick)
    }
    raf = requestAnimationFrame(tick)
    return () => cancelAnimationFrame(raf)
  }, [target, dur, reduce])
  return value
}

function Skeleton({ className }: { className?: string }) {
  return <div className={cn('animate-pulse rounded-[var(--vp-radius-control)] bg-vp-line/60', className)} />
}

interface KpiDef {
  key: string
  label: string
  icon: LucideIcon
  tone: KpiTone
  money?: boolean
  value: number | null
}

export default function DashboardPage() {
  const [period, setPeriod] = useState<Period>('this-month')

  const dash = useQuery({
    queryKey: ['dashboard', period],
    queryFn: async () => {
      const res = await api.get<
        ApiResult<{ rows: DashRow[]; info?: string; from?: string; to?: string }>
      >(`/dashboard?period=${period}`)
      return res.data.data ?? { rows: [] }
    },
  })

  const data = useMemo(() => parseRows(dash.data?.rows), [dash.data?.rows])
  const loading = dash.isLoading

  // ---- KPI definitions (only SP-backed values; rest stay "—") ----
  const kpis: KpiDef[] = [
    { key: 'revenue', label: 'Total Revenue', icon: DollarSign, tone: 'blue', money: true, value: data.income },
    { key: 'purchases', label: 'Total Purchases', icon: ShoppingCart, tone: 'magenta', money: true, value: null },
    { key: 'profit', label: 'Net Profit', icon: TrendingUp, tone: 'cyan', money: true, value: data.difference },
    { key: 'receivable', label: 'Receivables', icon: Wallet, tone: 'purple', money: true, value: data.receivable },
    { key: 'payable', label: 'Payables', icon: Landmark, tone: 'blue', money: true, value: data.payable },
    { key: 'jobs', label: 'Active Production Jobs', icon: Factory, tone: 'magenta', value: null },
    { key: 'employees', label: 'Employees', icon: Users, tone: 'cyan', value: null },
    { key: 'inventory', label: 'Inventory Value', icon: Package, tone: 'purple', money: true, value: null },
  ]

  // ---- Receivables vs Payables donut (only real SP numbers) ----
  const donutData = useMemo(() => {
    const out: { name: string; value: number; color: string }[] = []
    if (data.receivable != null && data.receivable > 0)
      out.push({ name: 'Receivables', value: data.receivable, color: '#1478F0' })
    if (data.payable != null && data.payable > 0)
      out.push({ name: 'Payables', value: data.payable, color: '#D4126E' })
    return out
  }, [data.receivable, data.payable])
  const donutTotal = donutData.reduce((s, x) => s + x.value, 0)

  // ---- Alerts from real SP data (customer balances) ----
  const alerts = useMemo(
    () =>
      data.customerBalances.map((b) => ({
        icon: Banknote,
        tone: 'info' as const,
        title: b.name,
        subtitle: 'Customer outstanding balance',
        tag: 'Receivable',
        day: '',
        amount: pkr(b.amount),
      })),
    [data.customerBalances],
  )

  function exportCsv() {
    const rows = dash.data?.rows ?? []
    const csv =
      'CODE,PARTICULARS,AMOUNT\n' +
      rows
        .map((r) =>
          [r.CODE ?? '', `"${(r.PARTICULARS ?? '').replace(/"/g, '""')}"`, r.AMOUNT ?? '']
            .join(','),
        )
        .join('\n')
    const blob = new Blob([csv], { type: 'text/csv' })
    const url = URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = `dashboard-${period}.csv`
    a.click()
    URL.revokeObjectURL(url)
  }

  const today = new Date().toLocaleDateString('en-GB', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  })

  return (
    <div className="space-y-5">
      {/* ===== Header row ===== */}
      <div className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <h1 className="text-[30px] font-extrabold leading-tight text-vp-ink">
            Business Overview
          </h1>
          <p className="mt-1 text-sm text-vp-muted">
            Welcome back • {today}
            {data.info ? ` · ${data.info}` : ''}
          </p>
        </div>
        <div className="flex flex-wrap items-center gap-2.5">
          <Select
            aria-label="Period"
            className="w-40"
            value={period}
            onChange={(e) => setPeriod(e.target.value as Period)}
            options={[
              { value: 'this-month', label: 'This Month' },
              { value: 'last-month', label: 'Last Month' },
              { value: 'this-year', label: 'This Year' },
            ]}
          />
          <Select
            aria-label="Branch"
            className="w-36 opacity-70"
            disabled
            value=""
            options={[{ value: '', label: 'All Branches' }]}
          />
          <Button onClick={exportCsv} disabled={loading || !dash.data?.rows?.length}>
            <Download className="h-4 w-4" />
            Export Report
          </Button>
        </div>
      </div>

      {/* ===== KPI row 1 ===== */}
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2 xl:grid-cols-4">
        {loading
          ? Array.from({ length: 4 }).map((_, i) => (
              <div key={i} className="vp-card p-5">
                <Skeleton className="h-12 w-12 rounded-[var(--vp-radius-control)]" />
                <Skeleton className="mt-3 h-3 w-24" />
                <Skeleton className="mt-2 h-7 w-32" />
              </div>
            ))
          : kpis.slice(0, 4).map((k, i) => (
              <motion.div
                key={k.key}
                initial={{ opacity: 0, y: 10 }}
                animate={{ opacity: 1, y: 0 }}
                transition={{ duration: 0.3, delay: i * 0.04 }}
              >
                <KpiCardView def={k} />
              </motion.div>
            ))}
      </div>

      {/* ===== KPI row 2 ===== */}
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2 xl:grid-cols-4">
        {loading
          ? Array.from({ length: 4 }).map((_, i) => (
              <div key={i} className="vp-card p-5">
                <Skeleton className="h-12 w-12 rounded-[var(--vp-radius-control)]" />
                <Skeleton className="mt-3 h-3 w-24" />
                <Skeleton className="mt-2 h-7 w-32" />
              </div>
            ))
          : kpis.slice(4).map((k, i) => (
              <motion.div
                key={k.key}
                initial={{ opacity: 0, y: 10 }}
                animate={{ opacity: 1, y: 0 }}
                transition={{ duration: 0.3, delay: (4 + i) * 0.04 }}
              >
                <KpiCardView def={k} />
              </motion.div>
            ))}
      </div>

      {/* ===== Chart panels ===== */}
      <motion.div
        className="grid gap-4 lg:grid-cols-2"
        initial={{ opacity: 0 }}
        animate={{ opacity: 1 }}
        transition={{ duration: 0.3, delay: 0.2 }}
      >
        <Panel title="Revenue vs Expenses">
          {loading ? (
            <Skeleton className="h-64 w-full" />
          ) : data.income == null && data.expense == null ? (
            <EmptyState
              icon={TrendingUp}
              title="No trend data yet"
              description="Monthly revenue and expense series are not available from the dashboard procedure."
            />
          ) : (
            <div className="h-64">
              <ResponsiveContainer width="100%" height="100%">
                <AreaChart
                  data={[{ name: 'Period', Revenue: data.income ?? 0, Expenses: data.expense ?? 0 }]}
                >
                  <defs>
                    <linearGradient id="revFill" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="0%" stopColor="#1478F0" stopOpacity={0.35} />
                      <stop offset="100%" stopColor="#1478F0" stopOpacity={0} />
                    </linearGradient>
                    <linearGradient id="expFill" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="0%" stopColor="#D4126E" stopOpacity={0.35} />
                      <stop offset="100%" stopColor="#D4126E" stopOpacity={0} />
                    </linearGradient>
                  </defs>
                  <CartesianGrid strokeDasharray="3 3" stroke="#E3EAF6" />
                  <XAxis dataKey="name" tick={{ fontSize: 12 }} />
                  <YAxis tick={{ fontSize: 12 }} tickFormatter={(v) => `${Math.round(v / 1000)}k`} />
                  <Tooltip formatter={(v) => pkr(Number(v))} />
                  <Area type="monotone" dataKey="Revenue" stroke="#1478F0" fill="url(#revFill)" strokeWidth={2} />
                  <Area type="monotone" dataKey="Expenses" stroke="#D4126E" fill="url(#expFill)" strokeWidth={2} />
                </AreaChart>
              </ResponsiveContainer>
            </div>
          )}
        </Panel>

        <Panel title="Receivables vs Payables">
          {loading ? (
            <Skeleton className="h-64 w-full" />
          ) : donutData.length === 0 ? (
            <EmptyState
              icon={PieChartIcon}
              title="No receivable/payable data"
              description="Outstanding balances are not available for this period."
            />
          ) : (
            <div className="flex items-center gap-4">
              <div className="relative h-56 w-56 shrink-0">
                <ResponsiveContainer width="100%" height="100%">
                  <PieChart>
                    <Pie
                      data={donutData}
                      dataKey="value"
                      nameKey="name"
                      innerRadius="62%"
                      outerRadius="88%"
                      paddingAngle={3}
                      strokeWidth={0}
                    >
                      {donutData.map((d) => (
                        <Cell key={d.name} fill={d.color} />
                      ))}
                    </Pie>
                    <Tooltip formatter={(v) => pkr(Number(v))} />
                  </PieChart>
                </ResponsiveContainer>
                <div className="pointer-events-none absolute inset-0 flex flex-col items-center justify-center">
                  <span className="text-[11px] font-semibold uppercase tracking-wide text-vp-muted">
                    Total
                  </span>
                  <span className="text-lg font-extrabold text-vp-ink">
                    {pkr(donutTotal)}
                  </span>
                </div>
              </div>
              <ul className="min-w-0 flex-1 space-y-3">
                {donutData.map((d) => (
                  <li key={d.name} className="flex items-center gap-2.5 text-sm">
                    <span
                      className="h-3 w-3 shrink-0 rounded-sm"
                      style={{ background: d.color }}
                    />
                    <span className="truncate text-vp-ink">{d.name}</span>
                    <span className="ml-auto font-bold text-vp-ink">{pkr(d.value)}</span>
                    <span className="w-12 text-right text-xs text-vp-muted">
                      {donutTotal ? `${((d.value / donutTotal) * 100).toFixed(0)}%` : '—'}
                    </span>
                  </li>
                ))}
              </ul>
            </div>
          )}
        </Panel>

        <Panel title="Production Status">
          {loading ? (
            <Skeleton className="h-64 w-full" />
          ) : (
            <EmptyState
              icon={Factory}
              title="No production data"
              description="Job status counts are not available from the dashboard procedure yet."
            />
          )}
        </Panel>

        <Panel title="Department Performance">
          {loading ? (
            <Skeleton className="h-64 w-full" />
          ) : (
            <EmptyState
              icon={Users}
              title="No department metrics"
              description="Department-level performance is not available from the dashboard procedure yet."
            />
          )}
        </Panel>
      </motion.div>

      {/* ===== Bottom row ===== */}
      <motion.div
        className="grid gap-4 lg:grid-cols-5"
        initial={{ opacity: 0 }}
        animate={{ opacity: 1 }}
        transition={{ duration: 0.3, delay: 0.3 }}
      >
        <Panel title="Recent Transactions" className="lg:col-span-3">
          {loading ? (
            <div className="space-y-2">
              {Array.from({ length: 5 }).map((_, i) => (
                <Skeleton key={i} className="h-9 w-full" />
              ))}
            </div>
          ) : (
            <EmptyState
              icon={FileText}
              title="No transactions"
              description="Voucher-level transaction data is not part of the dashboard procedure yet."
            />
          )}
        </Panel>

        <Panel title="Alerts & Follow-ups" className="lg:col-span-2">
          <PanelHeaderBadge count={alerts.length} />
          {loading ? (
            <div className="space-y-2">
              {Array.from({ length: 3 }).map((_, i) => (
                <Skeleton key={i} className="h-14 w-full" />
              ))}
            </div>
          ) : alerts.length === 0 ? (
            <EmptyState
              icon={CheckCircle2}
              title="All clear"
              description="No outstanding customer balances for this period."
            />
          ) : (
            <ul className="space-y-3">
              {alerts.map((a, i) => (
                <AlertRow key={i} {...a} />
              ))}
            </ul>
          )}
        </Panel>
      </motion.div>
    </div>
  )
}

// ---------- sub-components ----------

function KpiCardView({ def }: { def: KpiDef }) {
  const counted = useCountUp(def.value)
  const value =
    def.value == null
      ? '—'
      : def.money
        ? `Rs ${Math.round(counted).toLocaleString('en-US')}`
        : Math.round(counted).toLocaleString('en-US')
  return (
    <KpiCard
      icon={def.icon}
      label={def.label}
      value={value}
      tone={def.tone}
    />
  )
}

const ALERT_STYLES: Record<string, { icon: string; chip: string }> = {
  urgent: { icon: 'text-vp-danger', chip: 'bg-vp-danger/10 text-vp-danger' },
  warning: { icon: 'text-vp-warning', chip: 'bg-vp-warning/15 text-vp-warning-ink' },
  info: { icon: 'text-vp-info', chip: 'bg-vp-info/10 text-vp-info' },
  success: { icon: 'text-vp-success', chip: 'bg-vp-success/10 text-vp-success' },
}

function PanelHeaderBadge({ count }: { count: number }) {
  if (!count) return null
  return (
    <div className="-mt-2 mb-3">
      <Badge tone="brand">{count} open</Badge>
    </div>
  )
}

function AlertRow({
  icon: Icon,
  tone,
  title,
  subtitle,
  tag,
  day,
  amount,
}: {
  icon: LucideIcon
  tone: keyof typeof ALERT_STYLES
  title: string
  subtitle: string
  tag: string
  day: string
  amount?: string
}) {
  const s = ALERT_STYLES[tone]
  return (
    <li className="flex items-start gap-3 rounded-[var(--vp-radius-control)] border border-vp-line bg-white/60 p-3">
      <span className={cn('mt-0.5 shrink-0', s.icon)}>
        <Icon className="h-4.5 w-4.5" />
      </span>
      <div className="min-w-0 flex-1">
        <p className="truncate text-[13px] font-semibold text-vp-ink">{title}</p>
        <p className="truncate text-xs text-vp-muted">{subtitle}</p>
        <div className="mt-1.5 flex items-center gap-2">
          <span className={cn('rounded-[var(--vp-radius-pill)] px-2 py-0.5 text-[10px] font-bold', s.chip)}>
            {tag}
          </span>
          {day && <span className="text-[10px] text-vp-muted">{day}</span>}
        </div>
      </div>
      {amount && <span className="shrink-0 text-[13px] font-bold text-vp-ink">{amount}</span>}
    </li>
  )
}
