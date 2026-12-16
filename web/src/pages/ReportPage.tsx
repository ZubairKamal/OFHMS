import {
  Building2,
  Download,
  ExternalLink,
  FileSpreadsheet,
  Landmark,
  Printer,
  RotateCcw,
  User,
  Users,
  Wallet,
} from 'lucide-react'
import { useEffect, useMemo, useRef, useState } from 'react'
import { useLocation } from 'react-router-dom'
import { Button } from '../components/ui/button'
import { Combo } from '../components/Combo'
import { DatePicker } from '../components/DatePicker'
import { Field } from '../components/ui/field'
import { Input } from '../components/ui/input'
import { useAuth } from '../lib/auth'
import type { ReportSpec } from '../lib/reportSpecs'
import { cn } from '../lib/utils'

const FILTER_LABELS: Record<string, { label: string; lookup?: string }> = {
  deptt: { label: 'Department', lookup: 'department' },
  account: { label: 'Account', lookup: 'accountTrans' },
  accountGjrnl: { label: 'Account', lookup: 'accountGjrnl' },
  vendor: { label: 'Vendor', lookup: 'vendor' },
  employee: { label: 'Employee', lookup: 'employee' },
}

function isoDate(d: Date): string {
  return d.toISOString().slice(0, 10)
}

function defaultFrom(): string {
  const d = new Date()
  return isoDate(new Date(d.getFullYear(), d.getMonth(), 1))
}

function defaultTo(): string {
  const d = new Date()
  d.setDate(d.getDate() - 1)
  return isoDate(d)
}

function ReportIcon({ iconKey, className }: { iconKey: string; className?: string }) {
  const cls = cn('h-5 w-5', className)
  switch (iconKey) {
    case 'revenue': return <Wallet className={cls} />
    case 'expense': return <FileSpreadsheet className={cls} />
    case 'ledger': return <Landmark className={cls} />
    case 'trial': case 'postclosing': return <Building2 className={cls} />
    case 'income': case 'monthwise': return <FileSpreadsheet className={cls} />
    case 'balance': return <Building2 className={cls} />
    case 'special': return <Users className={cls} />
    case 'attendance': return <User className={cls} />
    default: return <FileSpreadsheet className={cls} />
  }
}

interface ReportFilterCardProps {
  spec: ReportSpec
  values: Record<string, unknown>
  onChange: (key: string, v: unknown) => void
  onPrint: () => void
  onReset: () => void
}

/** Shared filter card: title + icon, responsive filter grid, Print/Reset. */
export function ReportFilterCard({ spec, values, onChange, onPrint, onReset }: ReportFilterCardProps) {
  return (
    <div className="vp-card p-5">
      <div className="mb-4 flex items-center gap-3">
        <span className="flex h-10 w-10 items-center justify-center rounded-[var(--vp-radius-control)] bg-vp-grad text-white shadow-sm">
          <ReportIcon iconKey={spec.iconKey} />
        </span>
        <div>
          <h2 className="text-[17px] font-bold text-vp-ink">{spec.title}</h2>
          <p className="text-xs text-vp-muted">Set filters and print the report</p>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
        {spec.filters.map((f) => {
          if (f === 'fromto') {
            return (
              <div key="fromto" className="contents">
                <Field label="From" htmlFor="rpt-from">
                  <DatePicker
                    id="rpt-from"
                    value={values.from ? new Date(String(values.from)) : null}
                    onChange={(iso) => onChange('from', iso)}
                  />
                </Field>
                <Field label="To" htmlFor="rpt-to">
                  <DatePicker
                    id="rpt-to"
                    value={values.to ? new Date(String(values.to)) : null}
                    onChange={(iso) => onChange('to', iso)}
                  />
                </Field>
              </div>
            )
          }
          if (f === 'doc') {
            return (
              <Field key="doc" label={spec.docLabel ?? 'Document'} htmlFor="rpt-doc">
                <Combo
                  lookup={spec.docLookup}
                  value={(values.doc as string | number | null) ?? null}
                  onChange={(v) => onChange('doc', v)}
                  placeholder={`Select ${spec.docLabel ?? 'document'}…`}
                />
              </Field>
            )
          }
          if (f === 'employee') {
            return (
              <div key="employee" className="contents">
                <Field label={FILTER_LABELS.employee.label} htmlFor="rpt-employee">
                  <Combo
                    lookup={FILTER_LABELS.employee.lookup}
                    value={(values.employee as string | number | null) ?? null}
                    onChange={(v) => onChange('employee', v)}
                    placeholder="Select employee…"
                  />
                </Field>
                {(['loan', 'advance', 'absence'] as const).map((k) => (
                  <Field key={k} label={k[0].toUpperCase() + k.slice(1)} htmlFor={`rpt-${k}`}>
                    <Input
                      id={`rpt-${k}`}
                      type="number"
                      value={String(values[k] ?? '')}
                      onChange={(e) => onChange(k, e.target.value)}
                    />
                  </Field>
                ))}
              </div>
            )
          }
          const meta = FILTER_LABELS[f]
          return (
            <Field key={f} label={meta.label} htmlFor={`rpt-${f}`}>
              <Combo
                lookup={meta.lookup}
                value={(values[f] as string | number | null) ?? null}
                onChange={(v) => onChange(f, v)}
                placeholder={`All ${meta.label.toLowerCase()}s…`}
              />
            </Field>
          )
        })}
      </div>

      <div className="mt-4 flex items-center gap-2 border-t border-vp-line pt-4">
        <Button onClick={onPrint}>
          <Printer className="h-4 w-4" /> Print Report
        </Button>
        <Button variant="ghost" onClick={onReset}>
          <RotateCcw className="h-4 w-4" /> Reset
        </Button>
      </div>
    </div>
  )
}

interface ReportViewerProps {
  url: string | null
  loading: boolean
  onLoad: () => void
  compact?: boolean
}

/** Report card: toolbar (PDF / Print / new tab) + iframe with skeleton. */
export function ReportViewer({ url, loading, onLoad, compact }: ReportViewerProps) {
  const iframeRef = useRef<HTMLIFrameElement>(null)

  function printFrame() {
    try {
      iframeRef.current?.contentWindow?.focus()
      iframeRef.current?.contentWindow?.print()
    } catch {
      if (url) window.open(url, '_blank')
    }
  }

  return (
    <div className={cn('vp-card flex flex-col overflow-hidden', compact && 'h-full')}>
      <div className="flex flex-wrap items-center gap-2 border-b border-vp-line px-4 py-3">
        <h3 className="text-[15px] font-bold text-vp-ink">Report</h3>
        <div className="ml-auto flex items-center gap-2">
          <Button size="sm" variant="ghost" disabled={!url} onClick={printFrame} title="Save as PDF via print dialog">
            <Download className="h-4 w-4" /> PDF
          </Button>
          <Button size="sm" variant="ghost" disabled={!url} onClick={printFrame}>
            <Printer className="h-4 w-4" /> Print
          </Button>
          <Button
            size="sm"
            variant="ghost"
            disabled={!url}
            onClick={() => url && window.open(url, '_blank')}
          >
            <ExternalLink className="h-4 w-4" /> New Tab
          </Button>
        </div>
      </div>
      <div className="vp-keep-white relative min-h-[480px] flex-1 bg-white">
        {loading && (
          <div className="absolute inset-0 z-10 space-y-3 bg-white/80 p-6 backdrop-blur-[1px]">
            {Array.from({ length: 10 }).map((_, i) => (
              <div key={i} className="h-4 animate-pulse rounded bg-vp-line/70" style={{ width: `${85 - (i % 4) * 12}%` }} />
            ))}
          </div>
        )}
        {url ? (
          <iframe
            ref={iframeRef}
            title="Report"
            src={url}
            onLoad={onLoad}
            className="h-[70vh] w-full border-0"
          />
        ) : (
          <div className="flex h-[300px] items-center justify-center text-sm text-vp-muted">
            Choose filters and press Print Report
          </div>
        )}
      </div>
    </div>
  )
}

export function buildReportUrl(spec: ReportSpec, values: Record<string, unknown>, idOverride?: number): string {
  const p = new URLSearchParams()
  p.set('Report', spec.reportId)
  const has = (k: string) => spec.filters.includes(k as never)
  p.set('From', String(values.from ?? ''))
  p.set('To', String(values.to ?? ''))
  p.set('Deptt', String((has('deptt') ? values.deptt : null) ?? 0))
  p.set('Accnt', String(
    (has('account') ? values.account : null) ??
    (has('accountGjrnl') ? values.accountGjrnl : null) ??
    (has('vendor') ? values.vendor : null) ??
    (has('employee') ? values.employee : null) ?? 0,
  ))
  p.set('ID', String(idOverride ?? (has('doc') ? values.doc : null) ?? 0))
  p.set('Loan', String(values.loan ?? 0))
  p.set('Advance', String(values.advance ?? 0))
  p.set('Absence', String(values.absence ?? 0))
  return `/Report.aspx?${p.toString()}`
}

export function defaultValues(spec: ReportSpec): Record<string, unknown> {
  const v: Record<string, unknown> = {}
  if (spec.filters.includes('fromto')) {
    v.from = defaultFrom()
    v.to = defaultTo()
  }
  if (spec.filters.includes('employee')) {
    v.loan = ''
    v.advance = ''
    v.absence = ''
  }
  return v
}

/**
 * Generic report page: filter card (unless kind='print') + Report.aspx iframe.
 * Print kind = clean white full-screen layout with company header.
 */
export function ReportPage({ spec, fixedId }: { spec: ReportSpec; fixedId?: number }) {
  const { user } = useAuth()
  const location = useLocation()
  const isPrint = spec.kind === 'print'

  const navId = useMemo(() => {
    const state = location.state as { recordId?: number } | null
    const q = new URLSearchParams(location.search)
    return fixedId ?? state?.recordId ?? (Number(q.get('id')) || 0)
  }, [location, fixedId])

  const [values, setValues] = useState<Record<string, unknown>>(() => defaultValues(spec))
  const [url, setUrl] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)

  // Print pages auto-load when a record id was passed (legacy behaviour).
  useEffect(() => {
    if (isPrint && navId > 0 && !url) {
      setLoading(true)
      setUrl(buildReportUrl(spec, defaultValues(spec), navId))
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isPrint, navId])

  function run() {
    setLoading(true)
    setUrl(buildReportUrl(spec, values, isPrint ? navId : undefined))
  }

  function reset() {
    setValues(defaultValues(spec))
    setUrl(null)
    setLoading(false)
  }

  function onChange(key: string, v: unknown) {
    setValues((s) => ({ ...s, [key]: v }))
  }

  if (isPrint) {
    // Clean white print layout — no sidebar/gradients; company name from VCAMDESC.
    return (
      <div className="vp-keep-white fixed inset-0 z-50 flex flex-col bg-white">
        <div className="no-print flex items-center gap-3 border-b border-vp-line px-4 py-2">
          <span className="text-sm font-bold text-vp-ink">{user?.serviceName ?? 'Vision Print'}</span>
          <span className="text-sm text-vp-muted">— {spec.title}</span>
          <div className="ml-auto flex gap-2">
            <Button size="sm" variant="ghost" onClick={() => {
              const u = url ?? buildReportUrl(spec, values, navId)
              window.open(u, '_blank')
            }}>
              <ExternalLink className="h-4 w-4" /> New Tab
            </Button>
            <Button size="sm" onClick={() => {
              const u = url ?? buildReportUrl(spec, values, navId)
              setLoading(true)
              setUrl(u)
            }}>
              <Printer className="h-4 w-4" /> {url ? 'Reload' : 'Load'}
            </Button>
          </div>
        </div>
        <div className="vp-keep-white relative flex-1 bg-white">
          {loading && (
            <div className="absolute inset-0 z-10 space-y-3 bg-white/80 p-6">
              {Array.from({ length: 12 }).map((_, i) => (
                <div key={i} className="h-4 animate-pulse rounded bg-vp-line/70" style={{ width: `${90 - (i % 5) * 10}%` }} />
              ))}
            </div>
          )}
          {url ? (
            <iframe
              title={spec.title}
              src={url}
              onLoad={() => setLoading(false)}
              className="h-full w-full border-0"
            />
          ) : (
            <div className="flex h-full items-center justify-center">
              <Button onClick={() => {
                setLoading(true)
                setUrl(buildReportUrl(spec, values, navId))
              }}>
                <Printer className="h-4 w-4" /> Load Report
              </Button>
            </div>
          )}
        </div>
      </div>
    )
  }

  return (
    <div>
      <h1 className="mb-4 text-[30px] font-extrabold leading-tight text-vp-ink">
        {spec.title}
      </h1>
      {spec.filters.length > 0 && (
        <div className="mb-4">
          <ReportFilterCard
            spec={spec}
            values={values}
            onChange={onChange}
            onPrint={run}
            onReset={reset}
          />
        </div>
      )}
      <ReportViewer url={url} loading={loading} onLoad={() => setLoading(false)} />
    </div>
  )
}
