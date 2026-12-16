import { useQuery } from '@tanstack/react-query'
import { Navigate } from 'react-router-dom'
import { api, type ApiResult } from '../lib/api'

interface Module {
  moduleId: number
  name: string
}
interface ModulesData {
  modules: Module[]
  defaultModuleId: number | null
}
interface FeatureItem {
  kind: string
  featureId?: number
  children?: FeatureItem[]
}
interface FeaturesData {
  nodes: FeatureItem[]
  defaultFeatureId: number | null
}

/** `/` → resolve the default module's first feature (legacy landing behaviour). */
export function DefaultHome() {
  const modules = useQuery({
    queryKey: ['menu', 'modules'],
    queryFn: async () => {
      const res = await api.get<ApiResult<ModulesData>>('/menu/modules')
      return res.data.data ?? { modules: [], defaultModuleId: null }
    },
  })

  const moduleId =
    modules.data?.defaultModuleId ?? modules.data?.modules[0]?.moduleId ?? null

  const features = useQuery({
    queryKey: ['menu', 'features', moduleId],
    enabled: moduleId != null,
    queryFn: async () => {
      const res = await api.get<ApiResult<FeaturesData>>(
        `/menu/features?moduleId=${moduleId}`,
      )
      return res.data.data ?? { nodes: [], defaultFeatureId: null }
    },
  })

  if (modules.isLoading || (moduleId != null && features.isLoading)) {
    return <div className="p-6 text-sm text-vp-muted">Loading…</div>
  }

  const nodes = features.data?.nodes ?? []
  const first =
    nodes.find((n) => n.kind === 'item' && n.featureId != null) ??
    nodes.flatMap((n) => n.children ?? []).find((c) => c.featureId != null)
  const target = first?.featureId ?? features.data?.defaultFeatureId ?? 10

  return <Navigate to={`/f/${target}`} replace />
}
