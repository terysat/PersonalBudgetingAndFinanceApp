
# Spending Summary and Charts Test Plan

## 1. Project Information

- Project: Personal Budgeting and Finance App
- Feature: Spending Summaries and Charts
- Framework: ASP.NET Core MVC
- Database: SQLite
- ORM: Entity Framework Core
- Chart Library: Chart.js
- Authentication: ASP.NET Core Identity
- Testing Status: Pending

## 2. Purpose

Verify that income and expense records are correctly aggregated by date range, reporting period, expense category, and income source.

Verify that financial totals and charts match known sample data and remain accurate after records are created, edited, or deleted.

## 3. Calculation Rules

Total Income = Sum of income amounts

Total Expenses = Sum of expense amounts

Net Balance = Total Income - Total Expenses

Category Percentage =
(Category Total / Total Expenses) x 100

Savings Rate =
(Net Balance / Total Income) x 100

Savings rate is unavailable when total income
is zero or negative.

## 4. Known Sample Income Data

| Date | Source | Amount |
|---|---|---:|
| 2026-11-03 | Employment | 2000.00 |
| 2026-11-10 | Freelance | 500.00 |
| 2026-11-17 | Employment | 2000.00 |
| Total | | 4500.00 |

## 5. Known Sample Expense Data

| Date | Category | Amount |
|---|---|---:|
| 2026-11-03 | Housing | 1200.00 |
| 2026-11-10 | Groceries | 600.00 |
| 2026-11-17 | Transportation | 400.00 |
| 2026-11-20 | Entertainment | 250.00 |
| 2026-11-24 | Utilities | 350.00 |
| Total | | 2800.00 |

## 6. Expected Calculation Results

| Calculation | Expected | Actual | Status |
|---|---:|---|---|
| Total Income | 4500.00 | Pending | Pending |
| Total Expenses | 2800.00 | Pending | Pending |
| Net Balance | 1700.00 | Pending | Pending |
| Savings Rate | 37.78% | Pending | Pending |
| Income Count | 3 | Pending | Pending |
| Expense Count | 5 | Pending | Pending |

## 7. Category Aggregation Tests

| ID | Category | Expected Total | Expected Percentage | Status |
|---|---|---:|---:|---|
| CAT-01 | Housing | 1200.00 | 42.86% | Pending |
| CAT-02 | Groceries | 600.00 | 21.43% | Pending |
| CAT-03 | Transportation | 400.00 | 14.29% | Pending |
| CAT-04 | Utilities | 350.00 | 12.50% | Pending |
| CAT-05 | Entertainment | 250.00 | 8.93% | Pending |

Individual percentages may differ slightly from
100 percent when rounded independently.

## 8. Income Source Tests

| ID | Source | Expected Total | Status |
|---|---|---:|---|
| SRC-01 | Employment | 4000.00 | Pending |
| SRC-02 | Freelance | 500.00 | Pending |
| SRC-03 | Combined income | 4500.00 | Pending |

## 9. Reporting Period Tests

| ID | Test | Expected Result | Status |
|---|---|---|---|
| PERIOD-01 | Daily grouping | Records grouped by calendar day | Pending |
| PERIOD-02 | Weekly grouping | Records grouped Monday through Sunday | Pending |
| PERIOD-03 | Monthly grouping | Records grouped by calendar month | Pending |
| PERIOD-04 | Yearly grouping | Records grouped by calendar year | Pending |
| PERIOD-05 | Start date boundary | Records on start date included | Pending |
| PERIOD-06 | End date boundary | Records on end date included | Pending |
| PERIOD-07 | Records outside range | Records excluded | Pending |
| PERIOD-08 | Empty time interval | Zero totals displayed | Pending |
| PERIOD-09 | Invalid date range | Validation message displayed | Pending |
| PERIOD-10 | Invalid reporting interval | Validation message displayed | Pending |
| PERIOD-11 | Excessive date range | Validation message displayed | Pending |
| PERIOD-12 | Change grouping only | Overall totals remain unchanged | Pending |

## 10. Chart Tests

| ID | Test | Expected Result | Status |
|---|---|---|---|
| CHART-01 | Income and expense chart | Correct financial totals displayed | Pending |
| CHART-02 | Category doughnut chart | Correct category amounts displayed | Pending |
| CHART-03 | Financial trend chart | Correct period totals displayed | Pending |
| CHART-04 | Chart tooltips | Correct currency values displayed | Pending |
| CHART-05 | Change date filters | Charts reflect selected dates | Pending |
| CHART-06 | Empty report | Charts are not generated | Pending |
| CHART-07 | Mobile display | Charts remain readable | Pending |
| CHART-08 | Chart.js unavailable | Financial tables remain accessible | Pending |

## 11. Create, Edit, and Delete Tests

| ID | Operation | Expected Income | Expected Expenses | Expected Balance | Status |
|---|---|---:|---:|---:|---|
| CRUD-01 | Create 300 income | 4800 | 2800 | 2000 | Pending |
| CRUD-02 | Edit new income to 500 | 5000 | 2800 | 2200 | Pending |
| CRUD-03 | Delete new income | 4500 | 2800 | 1700 | Pending |
| CRUD-04 | Create 200 expense | 4500 | 3000 | 1500 | Pending |
| CRUD-05 | Edit new expense to 400 | 4500 | 3200 | 1300 | Pending |
| CRUD-06 | Delete new expense | 4500 | 2800 | 1700 | Pending |

Execute these tests in order using the original
sample data.

## 12. Edge Case Tests

| ID | Test | Expected Result | Status |
|---|---|---|---|
| EDGE-01 | No income or expenses | Empty state displayed | Pending |
| EDGE-02 | Income only | Expenses equal zero | Pending |
| EDGE-03 | Expenses only | Negative balance and unavailable savings rate | Pending |
| EDGE-04 | Expenses exceed income | Negative balance warning displayed | Pending |
| EDGE-05 | Income equals expenses | Zero net balance | Pending |
| EDGE-06 | No expenses | No category chart | Pending |
| EDGE-07 | Zero income | No division-by-zero exception | Pending |
| EDGE-08 | Change expense category | Category totals recalculate | Pending |
| EDGE-09 | Change transaction date | Correct reporting interval updated | Pending |
| EDGE-10 | Rename category | Updated category name displayed | Pending |

## 13. Security Tests

| ID | Test | Expected Result | Status |
|---|---|---|---|
| SEC-01 | Access without authentication | Redirected to login | Pending |
| SEC-02 | Records owned by another user | Excluded from report | Pending |
| SEC-03 | Other user's category | Category name not exposed | Pending |
| SEC-04 | Submit another user ID in URL | Authenticated user remains report owner | Pending |

## 14. Test Execution Summary

| Category | Total | Passed | Failed | Pending |
|---|---:|---:|---:|---:|
| Financial Calculations | 6 | 0 | 0 | 6 |
| Category Aggregation | 5 | 0 | 0 | 5 |
| Income Sources | 3 | 0 | 0 | 3 |
| Reporting Periods | 12 | 0 | 0 | 12 |
| Charts | 8 | 0 | 0 | 8 |
| Create/Edit/Delete | 6 | 0 | 0 | 6 |
| Edge Cases | 10 | 0 | 0 | 10 |
| Security | 4 | 0 | 0 | 4 |
| Total | 54 | 0 | 0 | 54 |

## 15. Failure Log

| Failure ID | Test ID | Actual Result | Root Cause | Correction | Retest |
|---|---|---|---|---|---|
| TBD | TBD | Pending execution | TBD | TBD | Pending |

All confirmed failures must be corrected and
retested before merging.

## 16. Files Implemented

- Models/ViewModels/SpendingSummaryViewModel.cs
- Services/ISpendingSummaryService.cs
- Services/SpendingSummaryService.cs
- Controllers/SpendingSummaryController.cs
- Views/SpendingSummary/Index.cshtml
- wwwroot/js/spending-summary.js
- wwwroot/css/spending-summary.css
- Documents/Spending-Summary-TestPlan.md

## 17. Existing Files Updated

- Program.cs
- Views/Shared/_Layout.cshtml

## 18. Acceptance Criteria

- [ ] Total income is calculated correctly.
- [ ] Total expenses are calculated correctly.
- [ ] Net balance is calculated correctly.
- [ ] Savings rate is calculated correctly.
- [ ] Expenses are grouped by category.
- [ ] Income is grouped by source.
- [ ] Daily aggregation works.
- [ ] Weekly aggregation works.
- [ ] Monthly aggregation works.
- [ ] Yearly aggregation works.
- [ ] Date filters work correctly.
- [ ] Income and expense chart displays correctly.
- [ ] Category chart displays correctly.
- [ ] Financial trend chart displays correctly.
- [ ] Empty reports are handled.
- [ ] Division-by-zero errors are prevented.
- [ ] Income edits and deletes update reports.
- [ ] Expense edits and deletes update reports.
- [ ] User ownership is enforced.
- [ ] Known sample data matches expected totals.
- [ ] Application builds successfully.
- [ ] All confirmed failures are corrected.
- [ ] Changes are reviewed before merge.

## 19. Final Results

- Tester:
- Test Date:
- Build Status: Pending
- Total Tests: 54
- Passed: Pending
- Failed: Pending
- Sample Data Comparison: Pending
- Merge Status: Not Ready

## 20. Conclusion

The spending summary feature aggregates financial records by reporting period, expense category, and income source.

Financial calculations are generated from current database records and displayed through Razor views and Chart.js visualizations.

Final verification requires comparing actual application results against the known sample data.

Testing Status: - Testing Status: Supplemental test plan.
Formal execution not documented.
