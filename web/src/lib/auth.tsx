import { useQuery, useQueryClient } from '@tanstack/react-query'
import {
  createContext,
  useCallback,
  useContext,
  useMemo,
  type ReactNode,
} from 'react'
import { api, type ApiResult } from './api'

export interface SessionUser {
  userId: number
  companyId: number
  userName: string
  serviceName: string
}

interface AuthState {
  user: SessionUser | null
  isAuthenticated: boolean
  isLoading: boolean
  login: (serviceId: number, userId: string, password: string) => Promise<void>
  logout: () => Promise<void>
  refresh: () => Promise<void>
}

const AuthContext = createContext<AuthState | null>(null)

async function fetchMe(): Promise<SessionUser | null> {
  try {
    const res = await api.get<ApiResult<SessionUser>>('/auth/me')
    return res.data.ok && res.data.data ? res.data.data : null
  } catch {
    return null
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const qc = useQueryClient()
  const me = useQuery({ queryKey: ['auth', 'me'], queryFn: fetchMe })

  const login = useCallback(
    async (serviceId: number, userId: string, password: string) => {
      const res = await api.post<ApiResult<SessionUser>>('/auth/login', {
        serviceId,
        userId,
        password,
      })
      if (!res.data.ok || !res.data.data) {
        throw new Error(res.data.message || 'Login failed')
      }
      qc.setQueryData(['auth', 'me'], res.data.data)
    },
    [qc],
  )

  const logout = useCallback(async () => {
    try {
      await api.post('/auth/logout')
    } finally {
      qc.setQueryData(['auth', 'me'], null)
      qc.clear()
    }
  }, [qc])

  const refresh = useCallback(async () => {
    await qc.invalidateQueries({ queryKey: ['auth', 'me'] })
  }, [qc])

  const value = useMemo<AuthState>(
    () => ({
      user: me.data ?? null,
      isAuthenticated: !!me.data,
      isLoading: me.isLoading,
      login,
      logout,
      refresh,
    }),
    [me.data, me.isLoading, login, logout, refresh],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth(): AuthState {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used inside AuthProvider')
  return ctx
}
