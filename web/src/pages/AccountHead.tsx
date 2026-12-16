import { CrudPage, type CrudPageConfig } from '../components/CrudPage'

// Mirrors UC/AccountHead.ascx: grid Code (grey)/Account/Parent Account/
// Description/Status (VCYSDESC) + hidden INACPRNT/INYSCODE/INACVRSN.
// Form: Name (required, varchar 50) / Description (varchar 1000) /
// Parent account combo (spAcchdCombo) / Status combo / read-only Code & Version.
// spAcchdDiscard has no UI trigger in legacy — intentionally not exposed.
const config: CrudPageConfig = {
  title: 'Chart of Accounts',
  endpoint: '/account-head',
  keyField: 'INACCODE',
  versionField: 'INACVRSN',
  columns: [
    { field: 'INACCODE', header: 'Code', width: 90, cellClass: 'text-slate-400' },
    { field: 'VCACNAME', header: 'Account', width: 200 },
    { field: 'VCACPRNT', header: 'Parent Account', width: 160 },
    { field: 'VCACDESC', header: 'Description', flex: 1 },
    { field: 'VCYSDESC', header: 'Status', width: 110 },
    { field: 'INACPRNT', header: 'Parent Code', hide: true },
    { field: 'INYSCODE', header: 'Status Code', hide: true },
    { field: 'INACVRSN', header: 'Version', hide: true },
  ],
  fields: [
    {
      name: 'INACCODE',
      label: 'Code',
      type: 'text',
      readOnly: true,
    },
    {
      name: 'VCACNAME',
      label: 'Name',
      type: 'text',
      required: true,
      maxLength: 50,
    },
    {
      name: 'VCACDESC',
      label: 'Description',
      type: 'text',
      maxLength: 1000,
    },
    {
      name: 'INACPRNT',
      label: 'Parent Account',
      type: 'lookup',
      lookup: 'accountHeadParent',
    },
    {
      name: 'INYSCODE',
      label: 'Status',
      type: 'lookup',
      lookup: 'status',
    },
    {
      name: 'INACVRSN',
      label: 'Version',
      type: 'hidden',
    },
  ],
  messages: {
    added: ({ newId, values }) =>
      `Account Code (${newId ?? ''}) along with Name (${values.VCACNAME ?? ''}) has been added successfully!`,
    updated: (values) =>
      `Account Code (${values.INACCODE ?? ''}) along with Name (${values.VCACNAME ?? ''}) has been updated successfully!`,
    deleted: (row) =>
      `Account Code (${row.INACCODE ?? ''}) along with Name (${row.VCACNAME ?? ''}) has been deleted successfully!`,
  },
}

export default function AccountHeadPage() {
  return <CrudPage config={config} />
}
