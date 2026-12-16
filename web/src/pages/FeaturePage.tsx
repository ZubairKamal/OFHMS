import { Suspense } from 'react'
import { useParams } from 'react-router-dom'
import { ComingSoon } from '../components/ComingSoon'
import { FEATURE_NAMES, featureRegistry } from '../lib/registry'

export function FeaturePage() {
  const { featureId } = useParams<{ featureId: string }>()
  const id = Number(featureId)
  const Page = featureRegistry[id]

  if (!Page) {
    return <ComingSoon />
  }

  return (
    <Suspense
      fallback={
        <div className="p-6 text-sm text-vp-muted">Loading…</div>
      }
    >
      <Page />
    </Suspense>
  )
}

export function featureTitle(id: number | undefined): string {
  return id != null ? FEATURE_NAMES[id] ?? `Feature ${id}` : ''
}
