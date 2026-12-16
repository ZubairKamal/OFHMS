import { useParams } from 'react-router-dom'
import { REPORT_SPECS } from '../lib/reportSpecs'
import { ReportPage } from './ReportPage'

/** /reports/:name — print vouchers + ad-hoc report names (legacy UCNAME_* targets). */
export function ReportsPage() {
  const { name } = useParams<{ name: string }>()
  const spec = name ? REPORT_SPECS[name] : undefined
  if (!spec) {
    return (
      <div className="vp-card p-8 text-center">
        <h1 className="text-[30px] font-extrabold leading-tight text-vp-ink">
          Report "{name ?? ''}"
        </h1>
        <p className="mt-2 text-sm text-vp-muted">Unknown report.</p>
      </div>
    )
  }
  return <ReportPage spec={spec} />
}
