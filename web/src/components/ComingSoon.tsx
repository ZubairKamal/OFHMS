import { useParams } from 'react-router-dom'
import { FEATURE_NAMES } from '../lib/registry'

export function ComingSoon() {
  const { featureId } = useParams<{ featureId: string }>()
  const id = Number(featureId)
  const name = FEATURE_NAMES[id] ?? `Feature ${featureId}`
  return (
    <div className="vp-card p-8 text-center">
      <h1 className="text-[30px] font-extrabold leading-tight text-vp-ink">{name}</h1>
      <p className="mt-2 text-sm text-vp-muted">
        This page is being migrated to the new UI (feature #{featureId}).
      </p>
    </div>
  )
}
