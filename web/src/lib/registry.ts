import { lazy, type ComponentType, type LazyExoticComponent } from 'react'
import { ComingSoon } from '../components/ComingSoon'

// Feature IDs mirror App_Code/Constants.cs (FEATURE_* constants).
// Pages are code-split via dynamic import — heavy pages (Dashboard charts,
// report viewers, master-detail grids) load on demand.
const comingSoon = lazy(() =>
  Promise.resolve({ default: ComingSoon as ComponentType }),
)

function cs() {
  return comingSoon
}

const dash = () =>
  import('../pages/Dashboard').then((m) => ({ default: m.default }))
const acctHd = () =>
  import('../pages/AccountHead').then((m) => ({ default: m.default }))
const dept = () =>
  import('../pages/Department').then((m) => ({ default: m.default }))
const users = () =>
  import('../pages/Users').then((m) => ({ default: m.default }))
const usprv = () =>
  import('../pages/UserPrivilege').then((m) => ({ default: m.default }))
const routine = () =>
  import('../pages/RoutineReportsPage').then((m) => ({
    default: m.RoutineReportsPage,
  }))
const rpt = (name: string) => () =>
  import('../pages/reportPages').then((m) => {
    const page = (m as unknown as Record<string, ComponentType>)[name]
    return { default: page ?? ComingSoon }
  })
const doc = (name: string) => () =>
  import('../pages/MasterDocs').then((m) => {
    const page = (m as unknown as Record<string, ComponentType>)[name]
    return { default: page ?? ComingSoon }
  })

export const featureRegistry: Record<
  number,
  LazyExoticComponent<ComponentType>
> = {
  10: lazy(dash), // FEATURE_DASHB Dashboard
  40: cs(), // FEATURE_VCTMP Temporary
  50: cs(), // FEATURE_SPJNL SpecialJournal
  70: lazy(acctHd), // FEATURE_ACCHD AccountHead
  80: lazy(dept), // FEATURE_DEPTT Department
  90: cs(), // FEATURE_TRANS Transaction
  100: cs(), // FEATURE_VENDR Vendor
  110: cs(), // FEATURE_GJRNL GeneralJournal
  120: cs(), // FEATURE_SUPPL Supplies
  130: cs(), // FEATURE_INVTY Inventory
  250: lazy(routine), // FEATURE_RTRPT RoutineReports
  260: lazy(rpt('RevenueReportPage')), // FEATURE_RVRPT RevenueReport
  270: lazy(rpt('ExpenseReportPage')), // FEATURE_EXRPT ExpenseReport
  280: lazy(rpt('GeneralLedgerPage')), // FEATURE_GLDGR GeneralLedger
  290: lazy(rpt('SpecialJournalsReportPage')), // FEATURE_SPJLS SpecialJournals
  300: lazy(rpt('TrialBalancePage')), // FEATURE_TRBLN TrialBalance
  310: lazy(doc('QuotationPage')), // FEATURE_QUOTN Quotation
  330: cs(), // FEATURE_ITEMS Items
  340: cs(), // FEATURE_CUSTM Customer
  350: lazy(rpt('QuotationReportPage')), // FEATURE_QSRPT QuotationReportSingle
  360: lazy(doc('DeliveryChallanPage')), // FEATURE_DCHLN DeliveryChallan
  380: lazy(rpt('DeliveryReportPage')), // FEATURE_DSRPT DeliveryReportSingle
  390: lazy(doc('InvoicePage')), // FEATURE_INVCE Invoice
  400: lazy(doc('PurchaseOrderPage')), // FEATURE_PORDR PurchaseOrder
  430: lazy(rpt('InvoiceReportPage')), // FEATURE_ISRPT InvoiceReportSingle
  440: lazy(rpt('SalesTaxInvoiceReportPage')), // FEATURE_STRPT SalesTaxInvoiceReport
  450: lazy(users), // FEATURE_USERS Users
  460: cs(), // FEATURE_USMOD UserModule
  470: lazy(usprv), // FEATURE_USPRV UserPrivilege
  480: cs(), // FEATURE_SPJNR SpecialJournalReceivable
  490: lazy(rpt('PostClosingTrialBalancePage')), // FEATURE_PCLTR PostClosingTrialBalance
  500: lazy(rpt('IncomeStatementPage')), // FEATURE_INSTM IncomeStatement
  510: lazy(rpt('BalanceSheetPage')), // FEATURE_BLSHT BalanceSheet
  520: lazy(rpt('IncomeStatementMonthwisePage')), // FEATURE_INSMM IncomeStatementMonthwise
  530: lazy(rpt('EmployeeAttendanceReportPage')), // FEATURE_EMATD EmployeeAttendanceReport
  540: cs(), // FEATURE_JCARD JobCard
  550: cs(), // FEATURE_JDLAY JobDelay
  560: cs(), // FEATURE_EMPLY Employee
  570: cs(), // FEATURE_EMSLB EmployeeSlab
  580: cs(), // FEATURE_EMPAT EmployeeAttendance
  590: cs(), // FEATURE_PRJOB PrintingJob
  600: cs(), // FEATURE_MIPRS MonthlyImpression
  610: cs(), // FEATURE_OVRTM Overtime
  620: cs(), // FEATURE_DIPRS DailyImpression
  630: cs(), // FEATURE_MEXPN MonthlyExpense
  640: cs(), // FEATURE_MINCO MontlyIncomeStatement
  650: cs(), // FEATURE_FATWA Ifta
  660: cs(), // FEATURE_PLANG Planning
  670: cs(), // FEATURE_GRCVB JobCardGenerateReceivable
  680: cs(), // FEATURE_RRCVB ReverseReceivable
  690: cs(), // FEATURE_RPYVB ReversePayable
}

// Human-readable names for ComingSoon + breadcrumbs (from Constants.cs UCNAME_*).
export const FEATURE_NAMES: Record<number, string> = {
  10: 'Dashboard',
  40: 'Temporary',
  50: 'Special Journal',
  70: 'Account Head',
  80: 'Department',
  90: 'Transaction',
  100: 'Vendor',
  110: 'General Journal',
  120: 'Supplies',
  130: 'Inventory',
  250: 'Routine Reports',
  260: 'Revenue Report',
  270: 'Expense Report',
  280: 'General Ledger',
  290: 'Special Journals',
  300: 'Trial Balance',
  310: 'Quotation',
  330: 'Items',
  340: 'Customer',
  350: 'Quotation Report',
  360: 'Delivery Challan',
  380: 'Delivery Report',
  390: 'Invoice',
  400: 'Purchase Order',
  430: 'Invoice Report',
  440: 'Sales Tax Invoice Report',
  450: 'Users',
  460: 'User Module',
  470: 'User Privilege',
  480: 'Special Journal Receivable',
  490: 'Post Closing Trial Balance',
  500: 'Income Statement',
  510: 'Balance Sheet',
  520: 'Income Statement Monthwise',
  530: 'Employee Attendance Report',
  540: 'Job Card',
  550: 'Job Delay',
  560: 'Employee',
  570: 'Employee Slab',
  580: 'Employee Attendance',
  590: 'Printing Job',
  600: 'Monthly Impression',
  610: 'Overtime',
  620: 'Daily Impression',
  630: 'Monthly Expense',
  640: 'Monthly Income Statement',
  650: 'Ifta',
  660: 'Planning',
  670: 'Job Card Generate Receivable',
  680: 'Reverse Receivable',
  690: 'Reverse Payable',
}
