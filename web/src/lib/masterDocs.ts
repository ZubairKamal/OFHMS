// UI metadata for the master-detail document pages (Quotation, Delivery
// Challan, Invoice, Purchase Order). Field keys double as the API body keys
// and match the SP column/parameter names — logic is unchanged.

export type DocFieldType = 'text' | 'number' | 'money' | 'date' | 'lookup'

export interface DocFieldDef {
  key: string
  label: string
  type: DocFieldType
  lookup?: string
  required?: boolean
}

export interface DocColDef {
  field: string
  header: string
  width?: number
  flex?: number
  hide?: boolean
}

export interface MasterDocSpec {
  id: 'quotation' | 'challan' | 'invoice' | 'porder'
  title: string
  /** Header grid columns (key/version columns are carried in rowData, hidden). */
  columns: DocColDef[]
  /** Add-header form fields. */
  fields: DocFieldDef[]
  /** Edit form fields when they differ from add (invoice edits the challan). */
  editFields?: DocFieldDef[]
  /** Row field holding the id used for edit/delete (invoice -> challan code). */
  editIdField?: string
  /** Item grid columns. */
  itemColumns: DocColDef[]
  /** Add-item form fields. */
  itemFields: DocFieldDef[]
  keyField: string
  versionField: string
  itemKeyField: string
  itemVersionField: string
  /** Summary strip mapping. */
  customerField: string
  refField?: string
  dateField: string
  statusField: string
  /** Grand-total column on the header row; falls back to sum of items. */
  totalField?: string
  /** Item qty/rate/desc/name columns for totals + mobile cards. */
  itemQtyField: string
  itemRateField: string
  itemDescField?: string
  itemNameField?: string
  /** Item amount column when the SP provides one. */
  itemAmountField?: string
}

const statusField = { key: 'INYSCODE', label: 'Status', type: 'lookup' as const, lookup: 'status', required: true }
const customerField = { key: 'INCSCODE', label: 'Customer', type: 'lookup' as const, lookup: 'customer', required: true }

export const MASTER_DOCS: Record<string, MasterDocSpec> = {
  quotation: {
    id: 'quotation',
    title: 'Quotation',
    columns: [
      { field: 'INQTCODE', header: 'Code', width: 80, hide: true },
      { field: 'VCCSNAME', header: 'Customer', flex: 1.4 },
      { field: 'VCQTOREF', header: 'Ref', width: 120 },
      { field: 'DTQTYREF', header: 'Date', width: 110 },
      { field: 'TICSTERM', header: 'Term', width: 90 },
      { field: 'MNQTAMNT', header: 'Amount', width: 120 },
      { field: 'VCYSDESC', header: 'Status', width: 110 },
      { field: 'INQTVRSN', header: 'Version', hide: true },
    ],
    fields: [
      customerField,
      { key: 'VCQTOREF', label: 'Quote Ref', type: 'text' },
      { key: 'DTQTOREF', label: 'Quote Date', type: 'date' },
      { key: 'VCQTYREF', label: 'Customer Ref', type: 'text' },
      { key: 'DTQTYREF', label: 'Required By', type: 'date' },
      { key: 'MNQTAMNT', label: 'Amount', type: 'money' },
      { key: 'TICSTERM', label: 'Term (days)', type: 'number' },
      statusField,
    ],
    itemColumns: [
      { field: 'INQICODE', header: 'Code', width: 80, hide: true },
      { field: 'VCITNAME', header: 'Item', flex: 2 },
      { field: 'INQIQNTY', header: 'Qty', width: 90 },
      { field: 'MNQIRATE', header: 'Rate', width: 110 },
      { field: 'MNQIAMNT', header: 'Amount', width: 120 },
      { field: 'INQIVRSN', header: 'Version', hide: true },
    ],
    itemFields: [
      { key: 'INITCODE', label: 'Item', type: 'lookup', lookup: 'item', required: true },
      { key: 'INQIQNTY', label: 'Quantity', type: 'number', required: true },
      { key: 'MNQIRATE', label: 'Rate', type: 'money', required: true },
      { key: 'VCQIDESC', label: 'Description', type: 'text' },
    ],
    keyField: 'INQTCODE',
    versionField: 'INQTVRSN',
    itemKeyField: 'INQICODE',
    itemVersionField: 'INQIVRSN',
    customerField: 'VCCSNAME',
    refField: 'VCQTOREF',
    dateField: 'DTQTYREF',
    statusField: 'VCYSDESC',
    totalField: 'MNQTAMNT',
    itemQtyField: 'INQIQNTY',
    itemRateField: 'MNQIRATE',
    itemDescField: 'VCQIDESC',
    itemNameField: 'VCITNAME',
    itemAmountField: 'MNQIAMNT',
  },

  challan: {
    id: 'challan',
    title: 'Delivery Challan',
    columns: [
      { field: 'INDCCODE', header: 'Code', width: 80, hide: true },
      { field: 'VCDCNMBR', header: 'Challan #', width: 130 },
      { field: 'VCCSNAME', header: 'Customer', flex: 1.4 },
      { field: 'VCDCYREF', header: 'Ref', width: 120 },
      { field: 'DTDCDATE', header: 'Date', width: 110 },
      { field: 'VCPONMBR', header: 'PO #', width: 140 },
      { field: 'VCYSDESC', header: 'Status', width: 110 },
      { field: 'INDCVRSN', header: 'Version', hide: true },
    ],
    fields: [
      { key: 'VCDCYREF', label: 'Ref', type: 'text' },
      { key: 'VCDCNMBR', label: 'Challan #', type: 'text', required: true },
      { key: 'DTDCDATE', label: 'Date', type: 'date', required: true },
      customerField,
      { key: 'INPOCODE', label: 'Purchase Order', type: 'lookup', lookup: 'purchaseOrder' },
      statusField,
    ],
    // spDchlnEdit has no @pVCDCNMBR — number is immutable on edit.
    editFields: [
      { key: 'VCDCYREF', label: 'Ref', type: 'text' },
      { key: 'DTDCDATE', label: 'Date', type: 'date', required: true },
      customerField,
      { key: 'INPOCODE', label: 'Purchase Order', type: 'lookup', lookup: 'purchaseOrder' },
      statusField,
    ],
    itemColumns: [
      { field: 'INDICODE', header: 'Code', width: 80, hide: true },
      { field: 'VCITNAME', header: 'Item', flex: 2 },
      { field: 'INDIQNTY', header: 'Qty', width: 90 },
      { field: 'MNDIRATE', header: 'Rate', width: 110 },
      { field: 'INDIVRSN', header: 'Version', hide: true },
    ],
    itemFields: [
      { key: 'INITCODE', label: 'Item', type: 'lookup', lookup: 'item', required: true },
      { key: 'INDIQNTY', label: 'Quantity', type: 'number', required: true },
      { key: 'MNDIRATE', label: 'Rate', type: 'money', required: true },
      { key: 'VCDIDESC', label: 'Description', type: 'text' },
    ],
    keyField: 'INDCCODE',
    versionField: 'INDCVRSN',
    itemKeyField: 'INDICODE',
    itemVersionField: 'INDIVRSN',
    customerField: 'VCCSNAME',
    refField: 'VCDCNMBR',
    dateField: 'DTDCDATE',
    statusField: 'VCYSDESC',
    itemQtyField: 'INDIQNTY',
    itemRateField: 'MNDIRATE',
    itemDescField: 'VCDIDESC',
    itemNameField: 'VCITNAME',
  },

  invoice: {
    id: 'invoice',
    title: 'Invoice',
    columns: [
      { field: 'INICCODE', header: 'Code', width: 80, hide: true },
      { field: 'VCICNMBR', header: 'Invoice #', width: 130 },
      { field: 'VCCSNAME', header: 'Customer', flex: 1.4 },
      { field: 'DTICDATE', header: 'Date', width: 110 },
      { field: 'VCDCNMBR', header: 'Challan #', width: 130 },
      { field: 'VCPONMBR', header: 'PO #', width: 140 },
      { field: 'VCYSDESC', header: 'Status', width: 110 },
      { field: 'INICVRSN', header: 'Version', hide: true },
    ],
    fields: [
      customerField,
      { key: 'VCICNMBR', label: 'Invoice #', type: 'text' },
      { key: 'DTICDATE', label: 'Date', type: 'date', required: true },
      // MNICGSTX / MNICAMNT are sent as 0 by the API (legacy hardcodes 0).
      { key: 'INDCCODE', label: 'Delivery Challan', type: 'lookup', lookup: 'deliveryChallan', required: true },
      statusField,
    ],
    // Legacy edits/deletes the linked challan via spDchlnEdit/spDchlnDelete.
    editFields: [
      { key: 'VCDCYREF', label: 'Challan Ref', type: 'text' },
      { key: 'DTDCDATE', label: 'Challan Date', type: 'date', required: true },
      customerField,
      { key: 'INPOCODE', label: 'Purchase Order', type: 'lookup', lookup: 'purchaseOrder' },
      statusField,
    ],
    editIdField: 'INDCCODE',
    itemColumns: [
      { field: 'INIICODE', header: 'Code', width: 80, hide: true },
      { field: 'VCITNAME', header: 'Item', flex: 2 },
      { field: 'INIIQNTY', header: 'Qty', width: 90 },
      { field: 'MNIIRATE', header: 'Rate', width: 110 },
      { field: 'INIIVRSN', header: 'Version', hide: true },
    ],
    itemFields: [
      { key: 'INITCODE', label: 'Item', type: 'lookup', lookup: 'item', required: true },
      { key: 'INIIQNTY', label: 'Quantity', type: 'number', required: true },
      { key: 'MNIIRATE', label: 'Rate', type: 'money', required: true },
      { key: 'VCIIDESC', label: 'Description', type: 'text' },
    ],
    keyField: 'INICCODE',
    versionField: 'INICVRSN',
    itemKeyField: 'INIICODE',
    itemVersionField: 'INIIVRSN',
    customerField: 'VCCSNAME',
    refField: 'VCICNMBR',
    dateField: 'DTICDATE',
    statusField: 'VCYSDESC',
    itemQtyField: 'INIIQNTY',
    itemRateField: 'MNIIRATE',
    itemDescField: 'VCIIDESC',
    itemNameField: 'VCITNAME',
  },

  porder: {
    id: 'porder',
    title: 'Purchase Order',
    columns: [
      { field: 'INPOCODE', header: 'Code', width: 80, hide: true },
      { field: 'VCPONMBR', header: 'PO #', width: 140 },
      { field: 'VCCSNAME', header: 'Customer', flex: 1.4 },
      { field: 'DTPODATE', header: 'Date', width: 110 },
      { field: 'MNPOTAMT', header: 'Total', width: 120 },
      { field: 'DTPODLVR', header: 'Delivery', width: 110 },
      { field: 'VCQTNMBR', header: 'Quotation', width: 140 },
      { field: 'VCYSDESC', header: 'Status', width: 110 },
      { field: 'INPOVRSN', header: 'Version', hide: true },
    ],
    fields: [
      customerField,
      { key: 'VCPOSACC', label: 'Supplier A/C', type: 'text' },
      { key: 'VCPONMBR', label: 'PO #', type: 'text' },
      { key: 'DTPODATE', label: 'PO Date', type: 'date', required: true },
      { key: 'VCPOADDR', label: 'Address', type: 'text' },
      { key: 'MNPOGSTX', label: 'GST', type: 'money' },
      { key: 'MNPOAMNT', label: 'Amount', type: 'money' },
      { key: 'DTPODLVR', label: 'Delivery Date', type: 'date' },
      { key: 'INQTCODE', label: 'Quotation', type: 'lookup', lookup: 'quotation' },
      statusField,
    ],
    itemColumns: [
      { field: 'INPICODE', header: 'Code', width: 80, hide: true },
      { field: 'VCITNAME', header: 'Item', flex: 2 },
      { field: 'INPIQNTY', header: 'Qty', width: 90 },
      { field: 'MNPIRATE', header: 'Rate', width: 110 },
      { field: 'MNPIAMNT', header: 'Amount', width: 120 },
      { field: 'INPIVRSN', header: 'Version', hide: true },
    ],
    itemFields: [
      { key: 'INITCODE', label: 'Item', type: 'lookup', lookup: 'item', required: true },
      { key: 'INPIQNTY', label: 'Quantity', type: 'number', required: true },
      { key: 'MNPIRATE', label: 'Rate', type: 'money', required: true },
      { key: 'VCPIDESC', label: 'Description', type: 'text' },
    ],
    keyField: 'INPOCODE',
    versionField: 'INPOVRSN',
    itemKeyField: 'INPICODE',
    itemVersionField: 'INPIVRSN',
    customerField: 'VCCSNAME',
    refField: 'VCPONMBR',
    dateField: 'DTPODATE',
    statusField: 'VCYSDESC',
    totalField: 'MNPOTAMT',
    itemQtyField: 'INPIQNTY',
    itemRateField: 'MNPIRATE',
    itemDescField: 'VCPIDESC',
    itemNameField: 'VCITNAME',
    itemAmountField: 'MNPIAMNT',
  },
}
