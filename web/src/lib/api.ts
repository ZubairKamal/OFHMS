import axios, { AxiosError } from 'axios'
import { toast } from 'sonner'

export interface ApiResult<T = unknown> {
  ok: boolean
  code: number
  message: string
  data: T | null
  newId: number | null
}

export class ApiError extends Error {
  status: number
  code: number
  data: unknown

  constructor(status: number, code: number, message: string, data: unknown = null) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.code = code
    this.data = data
  }
}

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE || '/api',
  // NOTE: no withCredentials and a neutral Accept header.
  // Same-origin session cookie is sent anyway; withCredentials:'include' plus
  // non-safelisted headers triggers a CORS preflight IIS Express can't answer.
  // Empirically, Accept: application/json makes fetch/XHR fail outright against
  // this IIS Express site ("Failed to fetch") while */* succeeds and the API
  // still returns JSON (JSON is the default formatter).
  headers: { Accept: '*/*' },
})

api.interceptors.response.use(
  (res) => res,
  (err: AxiosError<ApiResult>) => {
    const status = err.response?.status ?? 0
    const body = err.response?.data as
      | (ApiResult & { Message?: string; ExceptionMessage?: string })
      | undefined
    const message =
      body?.message ||
      body?.ExceptionMessage ||
      body?.Message ||
      err.message ||
      'Request failed'

    if (status === 401) {
      // HashRouter: the route lives in location.hash. Don't bounce the login
      // page itself into a redirect loop (bad-credentials login also 401s).
      if (!window.location.hash.startsWith('#/login')) {
        toast.error('Session expired — please sign in again.')
        window.location.hash = '#/login'
      }
    } else if (status === 403) {
      toast.error('Insufficient user privileges!')
    } else if (status === 409) {
      toast.error(message)
    }

    return Promise.reject(
      new ApiError(status, body?.code ?? status, message, body?.data ?? null),
    )
  },
)
