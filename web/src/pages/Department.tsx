import { CrudPage, type CrudPageConfig } from '../components/CrudPage'

// Mirrors UC/Department.ascx: grid columns Code (grey)/Acronym/Department
// (+hidden Status/Version), form Acronym (required, varchar 3) / Description /
// Status combo / read-only Code & Version. Success text = legacy wording.
const config: CrudPageConfig = {
  title: 'Department',
  endpoint: '/department',
  keyField: 'INDPCODE',
  versionField: 'INDPVRSN',
  columns: [
    { field: 'INDPCODE', header: 'Code', width: 90, cellClass: 'text-slate-400' },
    { field: 'VCDPACRN', header: 'Acronym', width: 140 },
    { field: 'VCDPDESC', header: 'Department', flex: 1 },
    { field: 'INYSCODE', header: 'Status', hide: true },
    { field: 'INDPVRSN', header: 'Version', hide: true },
  ],
  fields: [
    {
      name: 'INDPCODE',
      label: 'Code',
      type: 'text',
      readOnly: true,
    },
    {
      name: 'VCDPACRN',
      label: 'Acronym',
      type: 'text',
      required: true,
      maxLength: 3,
    },
    {
      name: 'VCDPDESC',
      label: 'Description',
      type: 'text',
    },
    {
      name: 'INYSCODE',
      label: 'Status',
      type: 'lookup',
      lookup: 'status',
    },
    {
      name: 'INDPVRSN',
      label: 'Version',
      type: 'hidden',
    },
  ],
  messages: {
    added: ({ newId, values }) =>
      `Department Code (${newId ?? ''}) along with Name (${values.VCDPDESC ?? ''}) has been added successfully!`,
    updated: (values) =>
      `Department Code (${values.INDPCODE ?? ''}) along with Name (${values.VCDPDESC ?? ''}) has been updated successfully!`,
    deleted: (row) =>
      `Department Code (${row.INDPCODE ?? ''}) along with Name (${row.VCDPDESC ?? ''}) has been deleted successfully!`,
  },
}

export default function DepartmentPage() {
  return <CrudPage config={config} />
}
