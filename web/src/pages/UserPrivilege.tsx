import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { Combo, type ComboOption } from '../components/Combo'
import { PrivilegesPanel } from '../components/PrivilegesPanel'
import { api, type ApiResult } from '../lib/api'

interface UserRow {
  INUSCODE: number
  VCUSNAME: string
  VCUSIDNT: string
  INAMCODE: number
  VCAMDESC: string
}

// Feature 470 — dedicated privileges screen. UC/UserPrivilege.ascx is a
// DeliveryChallan copy (spDchln*/spDitem*), so the real object x operation
// matrix uses the G1 endpoints: pick a user, then manage their USPRV grants.
export default function UserPrivilegePage() {
  const [userId, setUserId] = useState<string | number | null>(null)

  const users = useQuery({
    queryKey: ['users-for-privileges'],
    queryFn: async () => {
      const res = await api.get<ApiResult<{ items: UserRow[] }>>('/users')
      return res.data.data?.items ?? []
    },
    staleTime: 5 * 60 * 1000,
  })

  const options: ComboOption[] = (users.data ?? []).map((u) => ({
    value: u.INUSCODE,
    label: `${u.VCUSNAME} (${u.VCUSIDNT}) — ${u.VCAMDESC ?? ''}`,
  }))

  const selected = (users.data ?? []).find((u) => u.INUSCODE === userId) ?? null

  return (
    <div>
      <h1 className="mb-4 text-xl font-semibold text-navy-950">User Privilege</h1>
      <div className="mb-4 w-96">
        <Combo
          options={options}
          value={userId}
          onChange={setUserId}
          placeholder={users.isLoading ? 'Loading users…' : 'Select user…'}
        />
      </div>
      {selected ? (
        <PrivilegesPanel
          userId={selected.INUSCODE}
          userName={selected.VCUSNAME}
          serviceId={selected.INAMCODE}
        />
      ) : (
        <p className="text-sm text-vp-muted">
          Select a user to view and edit their object × operation privileges.
        </p>
      )}
    </div>
  )
}
