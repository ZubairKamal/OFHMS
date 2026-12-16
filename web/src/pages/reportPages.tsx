import { FEATURE_REPORTS, REPORT_SPECS } from '../lib/reportSpecs'
import { ReportPage } from './ReportPage'

function makePage(specKey: string) {
  return function ReportFeaturePage() {
    return <ReportPage spec={REPORT_SPECS[specKey]} />
  }
}

export const RevenueReportPage = makePage('RevenueReport')
export const ExpenseReportPage = makePage('ExpenseReport')
export const GeneralLedgerPage = makePage('GeneralLedger')
export const SpecialJournalsReportPage = makePage('SpecialJournal')
export const TrialBalancePage = makePage('TrialBalance')
export const QuotationReportPage = makePage('Quotation')
export const DeliveryReportPage = makePage('Delivery')
export const InvoiceReportPage = makePage('Invoice')
export const SalesTaxInvoiceReportPage = makePage('SalesTaxInvoice')
export const PostClosingTrialBalancePage = makePage('PostClosingTrialBalance')
export const IncomeStatementPage = makePage('IncomeStatement')
export const BalanceSheetPage = makePage('BalanceSheet')
export const IncomeStatementMonthwisePage = makePage('IncomeStatementMonthwise')
export const EmployeeAttendanceReportPage = makePage('EmployeeAttendanceReport')

export { FEATURE_REPORTS }
