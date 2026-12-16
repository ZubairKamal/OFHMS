import { MASTER_DOCS } from '../lib/masterDocs'
import { MasterDocPage } from './MasterDoc'

export const QuotationPage = () => <MasterDocPage spec={MASTER_DOCS.quotation} />
export const DeliveryChallanPage = () => <MasterDocPage spec={MASTER_DOCS.challan} />
export const InvoicePage = () => <MasterDocPage spec={MASTER_DOCS.invoice} />
export const PurchaseOrderPage = () => <MasterDocPage spec={MASTER_DOCS.porder} />
