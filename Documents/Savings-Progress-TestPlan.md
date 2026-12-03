
# Savings Progress Calculations and View — Test Plan

## 1. Project Information

- Project: Personal Budgeting and Finance App
- Feature: Savings Progress Calculations and View
- Framework: ASP.NET Core MVC
- Database: SQLite
- ORM: Entity Framework Core
- Authentication: ASP.NET Core Identity
- Testing Status: Pending

## 2. Purpose

The purpose of this test plan is to verify that savings
goal progress is calculated accurately and displayed
correctly to authenticated users.

The feature must calculate contributed amounts,
total saved, remaining amounts, and percentage complete.

The calculations must remain accurate after savings goals
and contributions are created, edited, or deleted.

## 3. Calculation Rules

Total Contributed = Sum of contribution amounts

Total Saved = Initial Amount + Total Contributed

Remaining Amount = Maximum of zero or
(Goal Amount - Total Saved)

Percent Complete = (Total Saved / Goal Amount) x 100

Progress Bar Percentage = Percent Complete
limited to the range of zero to 100.

A goal is completed when its total saved amount
is greater than or equal to its target amount.

A target amount of zero or less must not cause
a division-by-zero exception.

## 4. Calculation Test Cases

| ID | Target | Initial | Contributions | Saved | Remaining | Percent | Result |
|---|---:|---:|---:|---:|---:|---:|---|
| CALC-01 | 1000 | 0 | 0 | 0 | 1000 | 0% | Pending |
| CALC-02 | 1000 | 100 | 0 | 100 | 900 | 10% | Pending |
| CALC-03 | 1000 | 0 | 250 | 250 | 750 | 25% | Pending |
| CALC-04 | 1000 | 100 | 400 | 500 | 500 | 50% | Pending |
| CALC-05 | 1000 | 100 | 900 | 1000 | 0 | 100% | Pending |
| CALC-06 | 1000 | 100 | 1100 | 1200 | 0 | 120% | Pending |
| CALC-07 | 0 | 0 | 0 | 0 | 0 | 0% | Pending |
| CALC-08 | 300 | 0 | 100 | 100 | 200 | 33.33% | Pending |
| CALC-09 | 1000 | 1000 | 0 | 1000 | 0 | 100% | Pending |
| CALC-10 | 1000 | 1500 | 0 | 1500 | 0 | 150% | Pending |

## 5. Contribution Creation Tests

| ID | Description | Expected Result | Result |
|---|---|---|---|
| CREATE-01 | Add first contribution | Total contributed increases | Pending |
| CREATE-02 | Add multiple contributions | All amounts are included | Pending |
| CREATE-03 | Add contribution reaching target | Goal becomes completed | Pending |
| CREATE-04 | Add contribution exceeding target | Remaining stays zero | Pending |
| CREATE-05 | Create contribution for another user's goal | Request is rejected | Pending |

## 6. Edit Tests

| ID | Description | Expected Result | Result |
|---|---|---|---|
| EDIT-01 | Increase contribution amount | Progress increases | Pending |
| EDIT-02 | Decrease contribution amount | Progress decreases | Pending |
| EDIT-03 | Increase goal target | Percentage decreases | Pending |
| EDIT-04 | Decrease goal target | Percentage increases | Pending |
| EDIT-05 | Change initial amount | Total saved recalculates | Pending |
| EDIT-06 | Change goal name | Updated name is displayed | Pending |
| EDIT-07 | Change target date | Updated date is displayed | Pending |
| EDIT-08 | Move contribution between owned goals | Both goals recalculate | Pending |
| EDIT-09 | Edit another user's goal | Request is rejected | Pending |

## 7. Delete Tests

| ID | Description | Expected Result | Result |
|---|---|---|---|
| DEL-01 | Delete one contribution | Its amount is removed from progress | Pending |
| DEL-02 | Delete all contributions | Total contributed becomes zero | Pending |
| DEL-03 | Delete contribution from completed goal | Completion status recalculates | Pending |
| DEL-04 | Delete savings goal | Goal disappears from progress page | Pending |
| DEL-05 | Delete final savings goal | Empty state is displayed | Pending |
| DEL-06 | Access deleted goal progress | HTTP 404 is returned | Pending |

## 8. Empty and Invalid Goal Tests

| ID | Description | Expected Result | Result |
|---|---|---|---|
| EMPTY-01 | User has no savings goals | Empty state is displayed | Pending |
| EMPTY-02 | Goal has no contributions | Total contributed is zero | Pending |
| EMPTY-03 | Goal has initial amount only | Initial savings are included | Pending |
| EMPTY-04 | Target amount is zero | No division-by-zero error | Pending |
| EMPTY-05 | Target amount is negative | Invalid target status displayed | Pending |
| EMPTY-06 | Contribution description is empty | No description is displayed | Pending |

Invalid target tests should be performed using isolated
ViewModel test data if normal application validation
prevents invalid targets from being saved.

## 9. View Tests

| ID | Description | Expected Result | Result |
|---|---|---|---|
| VIEW-01 | Open savings progress page | All owned goals are displayed | Pending |
| VIEW-02 | Open progress details | Correct goal information is displayed | Pending |
| VIEW-03 | View contribution history | Contributions appear newest first | Pending |
| VIEW-04 | View completed goal | Completed status is displayed | Pending |
| VIEW-05 | View exceeded goal | Excess amount is displayed | Pending |
| VIEW-06 | View progress over 100 percent | Progress bar remains at 100 percent | Pending |
| VIEW-07 | View page on mobile device | Layout remains readable | Pending |
| VIEW-08 | Click Edit Goal | Existing edit page opens | Pending |
| VIEW-09 | Click Delete Goal | Existing delete confirmation opens | Pending |
| VIEW-10 | Click Back to Savings Progress | Progress overview opens | Pending |

## 10. Security Tests

| ID | Description | Expected Result | Result |
|---|---|---|---|
| SEC-01 | Access progress without login | Redirected to login | Pending |
| SEC-02 | Access another user's goal progress | HTTP 404 is returned | Pending |
| SEC-03 | View progress collection | Only owned goals are displayed | Pending |
| SEC-04 | View contribution history | Only owned goal contributions appear | Pending |
| SEC-05 | Access nonexistent goal ID | HTTP 404 is returned | Pending |

## 11. Database Persistence Tests

| ID | Description | Expected Result | Result |
|---|---|---|---|
| DB-01 | Create contribution and restart application | Correct progress remains | Pending |
| DB-02 | Edit contribution and restart application | Updated progress remains | Pending |
| DB-03 | Delete contribution and restart application | Deleted amount remains excluded | Pending |
| DB-04 | Edit goal target and restart application | Updated percentage remains correct | Pending |

## 12. Files Implemented

- Models/ViewModels/SavingsProgressViewModel.cs
- Services/ISavingsProgressService.cs
- Services/SavingsProgressService.cs
- Controllers/SavingsProgressController.cs
- Views/SavingsProgress/Index.cshtml
- Views/SavingsProgress/Details.cshtml
- wwwroot/css/savings-progress.css
- Documents/Savings-Progress-TestPlan.md

## 13. Existing Files Updated

- Program.cs
- Views/Shared/_Layout.cshtml

## 14. Acceptance Criteria

- [ ] Total contributed is calculated correctly.
- [ ] Initial savings are included exactly once.
- [ ] Total saved is calculated correctly.
- [ ] Remaining amount is calculated correctly.
- [ ] Percentage complete is calculated correctly.
- [ ] Progress bars display correctly.
- [ ] Completed goals are identified.
- [ ] Exceeded goals are handled correctly.
- [ ] Empty goals are handled correctly.
- [ ] Goals without contributions are handled correctly.
- [ ] Contribution edits update progress.
- [ ] Contribution deletes update progress.
- [ ] Savings goal edits update progress.
- [ ] Deleted goals disappear from the progress view.
- [ ] Division-by-zero errors are prevented.
- [ ] User ownership is enforced.
- [ ] Application builds without errors.
- [ ] Existing MVC functionality remains operational.
- [ ] Existing REST API functionality remains operational.
- [ ] Source code contains explanatory comments.
- [ ] Test results are documented.
- [ ] Changes are committed and pushed to GitHub.
- [ ] Changes are reviewed by teammates.

## 15. Test Execution Summary

| Category | Total | Passed | Failed | Pending |
|---|---:|---:|---:|---:|
| Calculations | 10 | 0 | 0 | 10 |
| Contribution Creation | 5 | 0 | 0 | 5 |
| Edits | 9 | 0 | 0 | 9 |
| Deletes | 6 | 0 | 0 | 6 |
| Empty and Invalid Goals | 6 | 0 | 0 | 6 |
| Views | 10 | 0 | 0 | 10 |
| Security | 5 | 0 | 0 | 5 |
| Database Persistence | 4 | 0 | 0 | 4 |
| Total | 55 | 0 | 0 | 55 |

## 16. Known Issues

No test results have been recorded yet.

Document any defects discovered during testing.

## 17. Final Results

- Tester:
- Test Date:
- Build Status: Pending
- Calculation Status: Pending
- View Status: Pending
- Edit Testing Status: Pending
- Delete Testing Status: Pending
- Security Status: Pending
- GitHub Submission Status: Pending

## 18. Conclusion

The savings progress feature is designed to provide
accurate and current savings goal information.

Progress calculations are generated from existing
savings goals and contribution records rather than
stored as duplicate database values.

This design allows progress to remain accurate
after financial records are created, edited, or deleted.

Final testing status: Pending execution.
