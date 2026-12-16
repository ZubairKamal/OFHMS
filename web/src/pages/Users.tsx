import { CrudPage, type CrudPageConfig } from '../components/CrudPage'
import { PrivilegesPanel } from '../components/PrivilegesPanel'

// Mirrors UC/Users.ascx: grid Code (grey)/Name/User ID/Service/Is Logged in/
// Status (+hidden INAMCODE, INDPCODE, INOBCODE, INYSCODE, INUSVRSN; VCUSPSWD is
// stripped server-side and never reaches the browser).
// Form: Code (ro) / User ID* / Name* / Service* / Password* / Confirm* /
// Status / Version (ro). Password is SHA1-hashed inside the SPs; required on
// edit too because spUsersEdit always rewrites the hash (legacy parity).
// Selecting a user row shows the privileges panel (OrderDetail equivalent).
const config: CrudPageConfig = {
  title: 'Users',
  endpoint: '/users',
  keyField: 'INUSCODE',
  versionField: 'INUSVRSN',
  columns: [
    { field: 'INUSCODE', header: 'Code', width: 70, cellClass: 'text-slate-400' },
    { field: 'VCUSNAME', header: 'Name', width: 160 },
    { field: 'VCUSIDNT', header: 'User ID', width: 140 },
    { field: 'VCAMDESC', header: 'Service', width: 200 },
    { field: 'BTUSLOGN', header: 'Login Allowed', width: 110 },
    { field: 'VCYSDESC', header: 'Status', width: 110 },
    { field: 'INAMCODE', header: 'Service Code', hide: true },
    { field: 'INYSCODE', header: 'Status Code', hide: true },
    { field: 'INUSVRSN', header: 'Version', hide: true },
  ],
  fields: [
    { name: 'INUSCODE', label: 'Code', type: 'text', readOnly: true },
    { name: 'VCUSIDNT', label: 'User ID', type: 'text', required: true, maxLength: 50 },
    { name: 'VCUSNAME', label: 'Name', type: 'text', required: true, maxLength: 50 },
    { name: 'INAMCODE', label: 'Service', type: 'lookup', lookup: 'service', required: true },
    { name: 'VCUSPSWD', label: 'Password', type: 'password', required: true, maxLength: 50 },
    {
      name: 'VCUSPSWDCnfrm',
      label: 'Confirm Password',
      type: 'password',
      required: true,
      submit: false,
    },
    { name: 'INYSCODE', label: 'Status', type: 'lookup', lookup: 'status' },
    { name: 'INUSVRSN', label: 'Version', type: 'hidden' },
  ],
  validate: (values) =>
    String(values.VCUSPSWD ?? '') !== String(values.VCUSPSWDCnfrm ?? '')
      ? 'Password Mismatch'
      : null,
  messages: {
    added: ({ newId }) => `User Code (${newId ?? ''}) has been added successfully!`,
    updated: (values) => `User Code (${values.INUSCODE ?? ''}) has been updated successfully!`,
    deleted: (row) => `User Code (${row.INUSCODE ?? ''}) has been deleted successfully!`,
  },
  detail: (row) => (
    <PrivilegesPanel
      userId={row.INUSCODE as number}
      userName={row.VCUSNAME as string}
      serviceId={row.INAMCODE as number}
    />
  ),
}

export default function UsersPage() {
  return <CrudPage config={config} />
}
