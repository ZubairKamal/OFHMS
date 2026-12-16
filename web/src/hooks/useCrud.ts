import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { api, ApiError, type ApiResult } from '../lib/api'
import { toast } from 'sonner'

export interface CrudConfig {
  /** Base API path, e.g. "/deptt". */
  endpoint: string
  /** Primary key field name sent on update/delete (optimistic-concurrency column). */
  keyField: string
  /** Version/row-version column sent on update/delete for 409 detection. */
  versionField?: string
}

interface ListResponse<T> {
  items?: T[]
  rows?: T[]
  data?: T[]
}

function unwrap<T>(payload: unknown): T[] {
  const p = payload as ListResponse<T> | T[] | null
  if (Array.isArray(p)) return p
  if (p && typeof p === 'object') {
    return p.items ?? p.rows ?? p.data ?? []
  }
  return []
}

/**
 * Generic CRUD hook: GET list, POST create, PUT update, DELETE.
 * Sends the version column on update/delete; on HTTP 409 the list is
 * refreshed and the server message is toasted ("record changed, reloading").
 */
export function useCrud<T extends object>(cfg: CrudConfig) {
  const qc = useQueryClient()
  const key = ['crud', cfg.endpoint]

  const list = useQuery({
    queryKey: key,
    queryFn: async () => {
      const res = await api.get<ApiResult<ListResponse<T> | T[]>>(
        cfg.endpoint,
      )
      if (!res.data.ok) throw new ApiError(500, res.data.code, res.data.message)
      return unwrap<T>(res.data.data)
    },
  })

  function invalidate() {
    qc.invalidateQueries({ queryKey: key })
  }

  const create = useMutation({
    mutationFn: async (body: Partial<T>) => {
      const res = await api.post<ApiResult<{ newId?: number }>>(cfg.endpoint, body)
      if (!res.data.ok) throw new ApiError(500, res.data.code, res.data.message)
      return res.data
    },
    onSuccess: invalidate,
  })

  const update = useMutation({
    mutationFn: async (row: T) => {
      const r = row as Record<string, unknown>
      const id = r[cfg.keyField]
      const body: Record<string, unknown> = { ...r }
      if (cfg.versionField) body[cfg.versionField] = r[cfg.versionField]
      const res = await api.put<ApiResult>(
        `${cfg.endpoint}/${encodeURIComponent(String(id))}`,
        body,
      )
      if (!res.data.ok) throw new ApiError(500, res.data.code, res.data.message)
      return res.data
    },
    onSuccess: invalidate,
    onError: (e) => {
      if (e instanceof ApiError && e.status === 409) {
        toast.error(e.message || 'Record changed by another user, please reload')
        invalidate()
      }
    },
  })

  const remove = useMutation({
    mutationFn: async (row: T) => {
      const r = row as Record<string, unknown>
      const id = r[cfg.keyField]
      const params = cfg.versionField
        ? { params: { version: r[cfg.versionField] } }
        : undefined
      const res = await api.delete<ApiResult>(
        `${cfg.endpoint}/${encodeURIComponent(String(id))}`,
        params,
      )
      if (!res.data.ok) throw new ApiError(500, res.data.code, res.data.message)
      return res.data
    },
    onSuccess: invalidate,
    onError: (e) => {
      if (e instanceof ApiError && e.status === 409) {
        toast.error(e.message || 'Record changed by another user, please reload')
        invalidate()
      }
    },
  })

  return {
    rows: list.data ?? [],
    isLoading: list.isLoading,
    isError: list.isError,
    error: list.error,
    refetch: list.refetch,
    create: create.mutateAsync,
    isCreating: create.isPending,
    update: update.mutateAsync,
    isUpdating: update.isPending,
    remove: remove.mutateAsync,
    isDeleting: remove.isPending,
  }
}
