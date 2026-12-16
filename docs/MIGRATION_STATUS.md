# Migration Status

Legacy WebForms (OFHMSLM) -> React SPA (`web/`). UI redesign tasks U1–U12 complete
(new shell, tokens, grids, forms, dialogs, reports, motion, responsive/a11y).

Status = backend/API migration state. UI = new React page exists in `featureRegistry`.

| # | Feature ID | Const | Legacy control (`UC/*.ascx`) | New page (web/src) | Status | UI |
|---|-----------|-------|------------------------------|--------------------|--------|----|
| 1 | 10 | `FEATURE_DASHB` | `Dashboard.ascx` | `pages/Dashboard.tsx` (`/api/dashboard`) | DONE | Done |
| 2 | 40 | `FEATURE_VCTMP` | `Temporary.ascx` | — | TODO | Todo |
| 3 | 50 | `FEATURE_SPJNL` | `SpecialJournal.ascx` | — | TODO | Todo |
| 4 | 70 | `FEATURE_ACCHD` | `AccountHead.ascx` | `pages/AccountHead.tsx` (`/api/account-head`) | DONE | Done |
| 5 | 80 | `FEATURE_DEPTT` | `Department.ascx` | `pages/Department.tsx` (`/api/department`) | DONE | Done |
| 6 | 90 | `FEATURE_TRANS` | `Transaction.ascx` | — | TODO | Todo |
| 7 | 100 | `FEATURE_VENDR` | `Vendor.ascx` | — | TODO | Todo |
| 8 | 110 | `FEATURE_GJRNL` | `GeneralJournal.ascx` | — | TODO | Todo |
| 9 | 120 | `FEATURE_SUPPL` | `Supplies.ascx` | — | TODO | Todo |
| 10 | 130 | `FEATURE_INVTY` | `Inventory.ascx` | — | TODO | Todo |
| 11 | 250 | `FEATURE_RTRPT` | `RoutineReports.ascx` | `pages/RoutineReportsPage.tsx` (Report.aspx) | DONE | Done |
| 12 | 260 | `FEATURE_RVRPT` | `RevenueReport.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 13 | 270 | `FEATURE_EXRPT` | `ExpenseReport.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 14 | 280 | `FEATURE_GLDGR` | `GeneralLedger.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 15 | 290 | `FEATURE_SPJLS` | `SpecialJournals.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 16 | 300 | `FEATURE_TRBLN` | `TrialBalance.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 17 | 310 | `FEATURE_QUOTN` | `Quotation.ascx` | `pages/MasterDoc.tsx` spec `quotation` (`/api/docs/quotation`) | DONE | Done |
| 18 | 330 | `FEATURE_ITEMS` | `Items.ascx` | — | TODO | Todo |
| 19 | 340 | `FEATURE_CUSTM` | `Customer.ascx` | — | TODO | Todo |
| 20 | 350 | `FEATURE_QSRPT` | `QuotationReportSingle.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 21 | 360 | `FEATURE_DCHLN` | `DeliveryChallan.ascx` | `pages/MasterDoc.tsx` spec `challan` (`/api/docs/challan`) | DONE | Done |
| 22 | 380 | `FEATURE_DSRPT` | `DeliveryReportSingle.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 23 | 390 | `FEATURE_INVCE` | `Invoice.ascx` | `pages/MasterDoc.tsx` spec `invoice` (`/api/docs/invoice`) | DONE | Done |
| 24 | 400 | `FEATURE_PORDR` | `PurchaseOrder.ascx` | `pages/MasterDoc.tsx` spec `porder` (`/api/docs/porder`) | DONE | Done |
| 25 | 430 | `FEATURE_ISRPT` | `InvoiceReportSingle.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 26 | 440 | `FEATURE_STRPT` | `SalesTaxInvoiceReport.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 27 | 450 | `FEATURE_USERS` | `Users.ascx` | `pages/Users.tsx` + `PrivilegesPanel` (`/api/users`, `/api/users/{id}/privileges`) | DONE | Done |
| 28 | 460 | `FEATURE_USMOD` | `UserModule.ascx` | — | BLOCKED — legacy page is an abandoned broken copy of Users.ascx (calls `spUsersAdd/Edit` with undeclared params → would crash); intended feature = user→module assignment (`USMOD` table + `spUsmodGrid` only; no `spUsmodAdd/Delete` exist). Needs new SPs before build. | Todo |
| 29 | 470 | `FEATURE_USPRV` | `UserPrivilege.ascx` | `pages/UserPrivilege.tsx` (reuses G1 privileges endpoints) | DONE | Done |
| 30 | 480 | `FEATURE_SPJNR` | `SpecialJournalReceivable.ascx` | — | TODO | Todo |
| 31 | 490 | `FEATURE_PCLTR` | `PostClosingTrialBalance.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 32 | 500 | `FEATURE_INSTM` | `IncomeStatement.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 33 | 510 | `FEATURE_BLSHT` | `BalanceSheet.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 34 | 520 | `FEATURE_INSMM` | `IncomeStatementMonthwise.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 35 | 530 | `FEATURE_EMATD` | `EmployeeAttendanceReport.ascx` | `pages/reportPages.tsx` → `ReportPage` | DONE | Done |
| 36 | 540 | `FEATURE_JCARD` | `JobCard.ascx` | — | TODO | Todo |
| 37 | 550 | `FEATURE_JDLAY` | `JobDelay.ascx` | — | TODO | Todo |
| 38 | 560 | `FEATURE_EMPLY` | `Employee.ascx` | — | TODO | Todo |
| 39 | 570 | `FEATURE_EMSLB` | `EmployeeSlab.ascx` | — | TODO | Todo |
| 40 | 580 | `FEATURE_EMPAT` | `EmployeeAttendance.ascx` | — | TODO | Todo |
| 41 | 590 | `FEATURE_PRJOB` | `PrintingJob.ascx` | — | TODO | Todo |
| 42 | 600 | `FEATURE_MIPRS` | `MonthlyImpression.ascx` | — | TODO | Todo |
| 43 | 610 | `FEATURE_OVRTM` | `Overtime.ascx` | — | TODO | Todo |
| 44 | 620 | `FEATURE_DIPRS` | `DailyImpression.ascx` | — | TODO | Todo |
| 45 | 630 | `FEATURE_MEXPN` | `MonthlyExpense.ascx` | — | TODO | Todo |
| 46 | 640 | `FEATURE_MINCO` | `MontlyIncomeStatement.ascx` | — | TODO | Todo |
| 47 | 650 | `FEATURE_FATWA` | `Ifta.ascx` (**does not exist**) | ComingSoon | ORPHAN — `YOBJT` row 650 "Ifta" (module 8, sort 100) is in the menu but has no UC and 0 `USPRV` grants; legacy would crash on click. Optional cleanup: `DELETE FROM YOBJT WHERE INOBCODE = 650` | Todo |
| 48 | 660 | `FEATURE_PLANG` | `Planning.ascx` | — | TODO | Todo |
| 49 | 670 | `FEATURE_GRCVB` | `JobCardGenerateReceivable.ascx` | — | TODO | Todo |
| 50 | 680 | `FEATURE_RRCVB` | `ReverseReceivable.ascx` | — | TODO | Todo |
| 51 | 690 | `FEATURE_RPYVB` | `ReversePayable.ascx` | — | TODO | Todo |

Generated from `App_Code/Constants.cs` + `Common.resolveControlName`.
Note: `PrintVoucher`, `PrintJournalVoucher`, `PrintInventoryOrder` are print helpers (UCNAME_VOCHR/JVCHR/INVOR) not routed via resolveControlName — they render via `ReportPage` (`/reports/PrintVoucher` etc.).

## Orphan UC files (safe to delete — no feature mapping, no references)

| File | Why safe |
|---|---|
| `UC/Category.ascx(.cs)` | `UCNAME_MKCTGRY`/`FEATURE_MKCTGRY` are commented out in `Constants.cs`; no other references |
| `UC/Customer1.ascx(.cs)` | No `UCNAME_*`, no references outside `UC.bak-step4/` backup |
| `UC/EmployeeAttendanceReport1.ascx(.cs)` | Duplicate of `EmployeeAttendanceReport`; `FEATURE_EMRPT` commented out |
| `UC/JobCard - Copy.ascx` | No code-behind file, zero references |
| `UC/_cardify.pl` | Perl script leftover, not a user control |
