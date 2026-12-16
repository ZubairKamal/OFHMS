import {
  ArrowDownLeft,
  ArrowUpRight,
  Building2,
  CheckCircle2,
  Landmark,
  RefreshCcw,
  Wallet,
} from 'lucide-react'
import { useState } from 'react'
import { ReportFilterCard, ReportViewer, buildReportUrl, defaultValues } from './ReportPage'
import { REPORT_SPECS, type ReportSpec } from '../lib/reportSpecs'
import { cn } from '../lib/utils'

// The 10 routine report types, mirroring UC/RoutineReports.ascx combo items.
const ROUTINE_REPORTS: { key: string; label: string; icon: typeof Wallet }[] = [
  { key: 'CostCenter', label: 'Cost Center', icon: Building2 },
  { key: 'CashPaymentByHead', label: 'Cash Payment by Head', icon: ArrowUpRight },
  { key: 'CashReceiptByHead', label: 'Cash Receipt by Head', icon: ArrowDownLeft },
  { key: 'BankPaymentByHead', label: 'Bank Payment by Head', icon: Landmark },
  { key: 'BankReceiptByHead', label: 'Bank Receipt by Head', icon: Wallet },
  { key: 'LiabilityByDepartment', label: 'Liability by Department', icon: Building2 },
  { key: 'LiabilityByVendor', label: 'Liability by Vendor', icon: Wallet },
  { key: 'LiabilityPaid', label: 'Liability Paid', icon: CheckCircle2 },
  { key: 'TemporaryByHead', label: 'Temporary by Head', icon: RefreshCcw },
  { key: 'TemporaryCleared', label: 'Temporary Cleared', icon: CheckCircle2 },
]

export function RoutineReportsPage() {
  const [selected, setSelected] = useState('CostCenter')
  const [values, setValues] = useState<Record<string, unknown>>({})
  const [url, setUrl] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)

  const spec: ReportSpec = REPORT_SPECS[selected]

  function run() {
    setLoading(true)
    const v = { ...defaultValues(REPORT_SPECS[selected]), ...values }
    setUrl(buildReportUrl(REPORT_SPECS[selected], v))
  }

  function reset() {
    setValues({})
    setUrl(null)
    setLoading(false)
  }

  function onChange(key: string, v: unknown) {
    setValues((s) => ({ ...s, [key]: v }))
  }

  return (
    <div>
      <h1 className="mb-4 text-[30px] font-extrabold leading-tight text-vp-ink">
        Routine Reports
      </h1>

      {/* Report type selector: grid of 10 icon cards */}
      <div className="vp-card mb-4 p-5">
        <h2 className="mb-3 text-[15px] font-bold text-vp-ink">Report Type</h2>
        <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-5">
          {ROUTINE_REPORTS.map((r) => {
            const Icon = r.icon
            const active = selected === r.key
            return (
              <button
                key={r.key}
                type="button"
                onClick={() => {
                  setSelected(r.key)
                  setUrl(null)
                }}
                aria-pressed={active}
                className={cn(
                  'flex flex-col items-center gap-2 rounded-[var(--vp-radius-card)] border bg-white/80 px-3 py-4 text-center transition-all',
                  'hover:border-vp-blue/50 hover:shadow-card',
                  active
                    ? 'border-transparent bg-vp-grad p-[2px] shadow-card'
                    : 'border-vp-line',
                )}
              >
                <span
                  className={cn(
                    'flex h-10 w-10 items-center justify-center rounded-[var(--vp-radius-control)]',
                    active ? 'bg-white/95 text-vp-blue' : 'bg-vp-grid-header text-vp-blue',
                  )}
                >
                  <Icon className="h-5 w-5" />
                </span>
                <span className={cn('text-xs font-semibold leading-tight', active ? 'text-vp-ink' : 'text-vp-muted')}>
                  {r.label}
                </span>
              </button>
            )
          })}
        </div>
      </div>

      <ReportFilterCard
        spec={spec}
        values={{ ...defaultValues(REPORT_SPECS[selected]), ...values }}
        onChange={onChange}
        onPrint={run}
        onReset={reset}
      />

      <div className="mt-4">
        <ReportViewer url={url} loading={loading} onLoad={() => setLoading(false)} />
      </div>
    </div>
  )
}
