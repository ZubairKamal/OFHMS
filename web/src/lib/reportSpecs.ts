// Report page specs. Every report renders through the legacy Report.aspx
// viewer: /Report.aspx?Report=<id>&From=<d>&To=<d>&Deptt=<d>&Accnt=<d>&ID=<n>
// &Loan=<n>&Advance=<n>&Absence=<n>  (same params the legacy UC iframes used).

export type FilterKind =
  | 'fromto'      // From + To date pickers (To defaults to yesterday)
  | 'deptt'       // Department combo -> Deptt
  | 'account'     // Account combo (spAcchdTransCombo) -> Accnt
  | 'accountGjrnl'// Account combo (spAcchdGjrnlCombo) -> Accnt
  | 'vendor'      // Vendor combo -> Accnt
  | 'employee'    // Employee combo -> Accnt + Loan/Advance/Absence numbers
  | 'doc'         // Single-document combo -> ID

export interface ReportSpec {
  /** Value of the Report= query param (also the .rdlc/SP suffix). */
  reportId: string
  title: string
  iconKey: string
  filters: FilterKind[]
  /** For kind 'doc': which lookup feeds the ID param. */
  docLookup?: 'quotation' | 'deliveryChallan' | 'invoice'
  docLabel?: string
  /** 'print' = clean print layout, no filter card, ID from navigation state. */
  kind?: 'print'
}

const FROM_TO: FilterKind[] = ['fromto']

export const REPORT_SPECS: Record<string, ReportSpec> = {
  // ---- Routine reports (feature 250 uses the icon-grid selector instead) ----
  CostCenter: { reportId: 'CostCenter', title: 'Cost Center', iconKey: 'routine', filters: FROM_TO },
  CashPaymentByHead: { reportId: 'CashPaymentByHead', title: 'Cash Payment by Head', iconKey: 'routine', filters: FROM_TO },
  CashReceiptByHead: { reportId: 'CashReceiptByHead', title: 'Cash Receipt by Head', iconKey: 'routine', filters: FROM_TO },
  BankPaymentByHead: { reportId: 'BankPaymentByHead', title: 'Bank Payment by Head', iconKey: 'routine', filters: FROM_TO },
  BankReceiptByHead: { reportId: 'BankReceiptByHead', title: 'Bank Receipt by Head', iconKey: 'routine', filters: FROM_TO },
  LiabilityByDepartment: { reportId: 'LiabilityByDepartment', title: 'Liability by Department', iconKey: 'routine', filters: FROM_TO },
  LiabilityByVendor: { reportId: 'LiabilityByVendor', title: 'Liability by Vendor', iconKey: 'routine', filters: FROM_TO },
  LiabilityPaid: { reportId: 'LiabilityPaid', title: 'Liability Paid', iconKey: 'routine', filters: FROM_TO },
  TemporaryByHead: { reportId: 'TemporaryByHead', title: 'Temporary by Head', iconKey: 'routine', filters: FROM_TO },
  TemporaryCleared: { reportId: 'TemporaryCleared', title: 'Temporary Cleared', iconKey: 'routine', filters: FROM_TO },

  // ---- Period reports ----
  RevenueReport: {
    reportId: 'RevenueReport', title: 'Revenue Report', iconKey: 'revenue',
    filters: ['fromto', 'deptt', 'account'],
  },
  ExpenseReport: {
    reportId: 'ExpenseReport', title: 'Expense Report', iconKey: 'expense',
    filters: ['fromto', 'deptt', 'account'],
  },
  GeneralLedger: {
    reportId: 'GeneralLedger', title: 'General Ledger', iconKey: 'ledger',
    filters: ['fromto', 'accountGjrnl'],
  },
  SpecialJournal: {
    reportId: 'SpecialJournal', title: 'Special Journals', iconKey: 'special',
    filters: ['fromto', 'vendor'],
  },
  TrialBalance: {
    reportId: 'TrialBalance', title: 'Trial Balance', iconKey: 'trial',
    filters: FROM_TO,
  },
  PostClosingTrialBalance: {
    reportId: 'PostClosingTrialBalance', title: 'Post Closing Trial Balance', iconKey: 'postclosing',
    filters: FROM_TO,
  },
  IncomeStatement: {
    reportId: 'IncomeStatement', title: 'Income Statement', iconKey: 'income',
    filters: FROM_TO,
  },
  IncomeStatementMonthwise: {
    reportId: 'IncomeStatementMonthwise', title: 'Income Statement Monthwise', iconKey: 'monthwise',
    filters: FROM_TO,
  },
  BalanceSheet: {
    reportId: 'BalanceSheet', title: 'Balance Sheet', iconKey: 'balance',
    filters: FROM_TO,
  },
  EmployeeAttendanceReport: {
    reportId: 'EmployeeAttendanceReport', title: 'Employee Attendance Report', iconKey: 'attendance',
    filters: ['fromto', 'employee'],
  },

  // ---- Single-document reports ----
  Quotation: {
    reportId: 'Quotation', title: 'Quotation Report', iconKey: 'quotation',
    filters: ['doc'], docLookup: 'quotation', docLabel: 'Quotation',
  },
  Delivery: {
    reportId: 'Delivery', title: 'Delivery Challan Report', iconKey: 'delivery',
    filters: ['doc'], docLookup: 'deliveryChallan', docLabel: 'Delivery Challan',
  },
  Invoice: {
    reportId: 'Invoice', title: 'Invoice Report', iconKey: 'invoice',
    filters: ['doc'], docLookup: 'invoice', docLabel: 'Invoice',
  },
  SalesTaxInvoice: {
    reportId: 'SalesTaxInvoice', title: 'Sales Tax Invoice Report', iconKey: 'salestax',
    filters: ['doc'], docLookup: 'invoice', docLabel: 'Invoice',
  },

  // ---- Print vouchers (clean print layout, ID from navigation state) ----
  PrintVoucher: { reportId: 'PrintVoucher', title: 'Print Voucher', iconKey: 'print', filters: [], kind: 'print' },
  PrintJournalVoucher: { reportId: 'PrintJournalVoucher', title: 'Print Journal Voucher', iconKey: 'print', filters: [], kind: 'print' },
  PrintInventoryOrder: { reportId: 'PrintInventoryOrder', title: 'Print Inventory Order', iconKey: 'print', filters: [], kind: 'print' },
}

/** Feature-id -> report spec key (featureRegistry wiring). */
export const FEATURE_REPORTS: Record<number, string> = {
  260: 'RevenueReport',
  270: 'ExpenseReport',
  280: 'GeneralLedger',
  290: 'SpecialJournal',
  300: 'TrialBalance',
  350: 'Quotation',
  380: 'Delivery',
  430: 'Invoice',
  440: 'SalesTaxInvoice',
  490: 'PostClosingTrialBalance',
  500: 'IncomeStatement',
  510: 'BalanceSheet',
  520: 'IncomeStatementMonthwise',
  530: 'EmployeeAttendanceReport',
}
