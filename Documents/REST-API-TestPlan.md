
# REST API Endpoints — Test Plan

## 1. Project Information

- Project: Personal Budgeting and Finance App
- Assignment: REST API Endpoints
- Components: Income, Savings Goals, and Contributions
- Framework: ASP.NET Core .NET 10
- Database: SQLite
- ORM: Entity Framework Core
- Authentication: ASP.NET Core Identity
- Data Format: JSON
- Testing Status: Pending

## 2. Purpose

The purpose of this test plan is to verify that the REST API
endpoints for Income, Savings Goals, and Savings Contributions
correctly perform all required CRRUD operations.

The API must validate submitted information, return appropriate
HTTP status codes, and ensure that authenticated users can only
access and modify financial records that belong to them.

## 3. Testing Objectives

- Verify that GET collection endpoints retrieve owned records.
- Verify that GET item endpoints retrieve individual records.
- Verify that POST endpoints create new records.
- Verify that PUT endpoints update existing records.
- Verify that DELETE endpoints remove existing records.
- Verify that invalid requests return HTTP 400.
- Verify that unauthenticated requests return HTTP 401.
- Verify that missing records return HTTP 404.
- Verify that users cannot access another user's records.
- Verify that changes persist in the SQLite database.
- Verify that state-changing requests require antiforgery tokens.

## 4. Testing Environment

The application will be tested using the following tools:

- Visual Studio Code
- PowerShell terminal
- ASP.NET Core Web API
- Entity Framework Core
- SQLite database
- Browser Developer Tools
- JavaScript Fetch API
- Git and GitHub

### Build and Run Commands

```powershell
dotnet restore
dotnet build
dotnet ef database update
dotnet run
```

The application must build successfully before functional
testing begins.

## 5. REST API Endpoint Reference

### Income Endpoints

| Method | Endpoint | Expected Status |
|--------|----------|-----------------|
| GET | /api/income | 200 OK |
| GET | /api/income/{id} | 200 OK |
| POST | /api/income | 201 Created |
| PUT | /api/income/{id} | 204 No Content |
| DELETE | /api/income/{id} | 204 No Content |

### Savings Goal Endpoints

| Method | Endpoint | Expected Status |
|--------|----------|-----------------|
| GET | /api/savingsgoals | 200 OK |
| GET | /api/savingsgoals/{id} | 200 OK |
| POST | /api/savingsgoals | 201 Created |
| PUT | /api/savingsgoals/{id} | 204 No Content |
| DELETE | /api/savingsgoals/{id} | 204 No Content |

### Savings Contribution Endpoints

| Method | Endpoint | Expected Status |
|--------|----------|-----------------|
| GET | /api/contributions | 200 OK |
| GET | /api/contributions/{id} | 200 OK |
| POST | /api/contributions | 201 Created |
| PUT | /api/contributions/{id} | 204 No Content |
| DELETE | /api/contributions/{id} | 204 No Content |

### Additional Endpoints

| Method | Endpoint | Expected Status |
|--------|----------|-----------------|
| GET | /api/antiforgery | 200 OK |
| GET | /api/contributions?savingsGoalId={id} | 200 OK |

## 6. HTTP Status Codes

| Status Code | Description |
|-------------|-------------|
| 200 OK | The requested records were successfully retrieved. |
| 201 Created | A new record was successfully created. |
| 204 No Content | A record was successfully updated or deleted. |
| 400 Bad Request | The submitted information or security token is invalid. |
| 401 Unauthorized | The user is not authenticated. |
| 403 Forbidden | The authenticated user lacks required permission. |
| 404 Not Found | The requested record is missing or inaccessible. |

## 7. Income API Test Cases

| Test ID | Test Description | Expected Status | Result |
|---------|------------------|-----------------|--------|
| INC-01 | Retrieve all owned income records | 200 | Pending |
| INC-02 | Retrieve an existing income record | 200 | Pending |
| INC-03 | Create a valid income record | 201 | Pending |
| INC-04 | Update an existing income record | 204 | Pending |
| INC-05 | Delete an existing income record | 204 | Pending |
| INC-06 | Retrieve a nonexistent income record | 404 | Pending |
| INC-07 | Update a nonexistent income record | 404 | Pending |
| INC-08 | Delete a nonexistent income record | 404 | Pending |
| INC-09 | Create income with a negative amount | 400 | Pending |
| INC-10 | Create income with a zero amount | 400 | Pending |
| INC-11 | Create income without a source | 400 | Pending |
| INC-12 | Create income without a date | 400 | Pending |
| INC-13 | Retrieve another user's income record | 404 | Pending |
| INC-14 | Update another user's income record | 404 | Pending |
| INC-15 | Delete another user's income record | 404 | Pending |
| INC-16 | Update income using invalid data | 400 | Pending |

### Valid Income Test Data

```json
{
    "incomeAmount": 2500.00,
    "incomeSource": "Employment",
    "incomeDate": "2026-11-28",
    "incomeDescription": "Monthly paycheck"
}
```

### Invalid Income Test Data

```json
{
    "incomeAmount": -100.00,
    "incomeSource": "",
    "incomeDate": "2026-11-28",
    "incomeDescription": "Invalid income test"
}
```

Expected Result: HTTP 400 Bad Request.

## 8. Savings Goal API Test Cases

| Test ID | Test Description | Expected Status | Result |
|---------|------------------|-----------------|--------|
| GOAL-01 | Retrieve all owned savings goals | 200 | Pending |
| GOAL-02 | Retrieve an existing savings goal | 200 | Pending |
| GOAL-03 | Create a valid savings goal | 201 | Pending |
| GOAL-04 | Update an existing savings goal | 204 | Pending |
| GOAL-05 | Delete an existing savings goal | 204 | Pending |
| GOAL-06 | Retrieve a nonexistent savings goal | 404 | Pending |
| GOAL-07 | Update a nonexistent savings goal | 404 | Pending |
| GOAL-08 | Delete a nonexistent savings goal | 404 | Pending |
| GOAL-09 | Create a goal without a name | 400 | Pending |
| GOAL-10 | Create a goal with a negative target amount | 400 | Pending |
| GOAL-11 | Create a goal with a zero target amount | 400 | Pending |
| GOAL-12 | Create a goal with a negative initial amount | 400 | Pending |
| GOAL-13 | Create a goal without a target date | 400 | Pending |
| GOAL-14 | Retrieve another user's savings goal | 404 | Pending |
| GOAL-15 | Update another user's savings goal | 404 | Pending |
| GOAL-16 | Delete another user's savings goal | 404 | Pending |
| GOAL-17 | Update a goal using invalid data | 400 | Pending |

### Valid Savings Goal Test Data

```json
{
    "goalName": "Emergency Fund",
    "goalAmount": 5000.00,
    "initialAmount": 250.00,
    "targetDate": "2027-12-31",
    "goalDescription": "Save money for emergency expenses"
}
```

### Invalid Savings Goal Test Data

```json
{
    "goalName": "",
    "goalAmount": -500.00,
    "initialAmount": -100.00,
    "targetDate": "2027-12-31",
    "goalDescription": "Invalid savings goal test"
}
```

Expected Result: HTTP 400 Bad Request.

## 9. Savings Contribution API Test Cases

| Test ID | Test Description | Expected Status | Result |
|---------|------------------|-----------------|--------|
| CONT-01 | Retrieve all owned contributions | 200 | Pending |
| CONT-02 | Retrieve an existing contribution | 200 | Pending |
| CONT-03 | Create a valid contribution | 201 | Pending |
| CONT-04 | Update an existing contribution | 204 | Pending |
| CONT-05 | Delete an existing contribution | 204 | Pending |
| CONT-06 | Retrieve a nonexistent contribution | 404 | Pending |
| CONT-07 | Update a nonexistent contribution | 404 | Pending |
| CONT-08 | Delete a nonexistent contribution | 404 | Pending |
| CONT-09 | Create a contribution with a negative amount | 400 | Pending |
| CONT-10 | Create a contribution with a zero amount | 400 | Pending |
| CONT-11 | Create a contribution without a date | 400 | Pending |
| CONT-12 | Create a contribution with an invalid goal ID of zero | 400 | Pending |
| CONT-13 | Create a contribution for a nonexistent goal | 404 | Pending |
| CONT-14 | Create a contribution for another user's goal | 404 | Pending |
| CONT-15 | Retrieve another user's contribution | 404 | Pending |
| CONT-16 | Update another user's contribution | 404 | Pending |
| CONT-17 | Delete another user's contribution | 404 | Pending |
| CONT-18 | Filter contributions by an owned savings goal | 200 | Pending |
| CONT-19 | Move a contribution to another user's goal | 404 | Pending |
| CONT-20 | Update a contribution using invalid data | 400 | Pending |

### Valid Contribution Test Data

Replace savingsGoalId with the ID of an existing savings goal
belonging to the authenticated test user.

```json
{
    "savingsGoalId": 1,
    "contributionAmount": 100.00,
    "contributionDate": "2026-11-28",
    "contributionDescription": "Monthly savings deposit"
}
```

### Invalid Contribution Test Data

```json
{
    "savingsGoalId": 1,
    "contributionAmount": -100.00,
    "contributionDate": "2026-11-28",
    "contributionDescription": "Invalid contribution test"
}
```

Expected Result: HTTP 400 Bad Request.

## 10. Authentication and Authorization Testing

All financial API endpoints require authentication.

Two separate test accounts should be created to verify that
financial records are restricted to their owners.

### Test Accounts

- User A: First test account.
- User B: Second test account.

### Testing Procedure

1. Log in as User A.
2. Create an income record.
3. Create a savings goal.
4. Create a contribution for the savings goal.
5. Record the IDs of the created records.
6. Log out of User A.
7. Log in as User B.
8. Retrieve a new antiforgery token.
9. Attempt to retrieve User A's records.
10. Attempt to update User A's records.
11. Attempt to delete User A's records.
12. Attempt to contribute to User A's savings goal.
13. Verify that User A's records remain unchanged.

### Security Test Cases

| Test ID | Test Description | Expected Result | Result |
|---------|------------------|-----------------|--------|
| SEC-01 | Access income without authentication | 401 | Pending |
| SEC-02 | Access savings goals without authentication | 401 | Pending |
| SEC-03 | Access contributions without authentication | 401 | Pending |
| SEC-04 | Retrieve antiforgery token while authenticated | 200 | Pending |
| SEC-05 | Retrieve antiforgery token without authentication | 401 | Pending |
| SEC-06 | Submit POST without antiforgery token | 400 | Pending |
| SEC-07 | Submit PUT without antiforgery token | 400 | Pending |
| SEC-08 | Submit DELETE without antiforgery token | 400 | Pending |
| SEC-09 | Access another user's record | 404 | Pending |
| SEC-10 | Submit another user's UserId during creation | Ownership remains with authenticated user | Pending |
| SEC-11 | Retrieve income collection | Only owned records returned | Pending |
| SEC-12 | Retrieve savings goal collection | Only owned records returned | Pending |
| SEC-13 | Retrieve contribution collection | Only owned records returned | Pending |

## 11. Database Persistence Testing

Database persistence testing verifies that API operations
correctly modify records stored in the SQLite database.

| Test ID | Test Description | Expected Result | Result |
|---------|------------------|-----------------|--------|
| DB-01 | Create income and restart application | Income remains stored | Pending |
| DB-02 | Create savings goal and restart application | Goal remains stored | Pending |
| DB-03 | Create contribution and restart application | Contribution remains stored | Pending |
| DB-04 | Update an income record | Updated values are stored | Pending |
| DB-05 | Update a savings goal | Updated values are stored | Pending |
| DB-06 | Update a contribution | Updated values are stored | Pending |
| DB-07 | Delete an income record | Record is removed | Pending |
| DB-08 | Delete a contribution | Record is removed | Pending |
| DB-09 | Delete a savings goal | Record is removed | Pending |
| DB-10 | Delete a goal containing contributions | Related contributions are handled according to cascade configuration | Pending |
| DB-11 | Submit invalid data | Invalid changes are not saved | Pending |

## 12. Additional Validation Testing

- [ ] Reject malformed JSON requests.
- [ ] Reject missing required fields.
- [ ] Reject whitespace-only income sources.
- [ ] Reject whitespace-only savings goal names.
- [ ] Reject negative financial amounts.
- [ ] Reject zero income amounts.
- [ ] Reject zero savings goal target amounts.
- [ ] Reject zero contribution amounts.
- [ ] Reject invalid date formats.
- [ ] Reject contributions for nonexistent savings goals.
- [ ] Prevent unauthorized ownership changes.
- [ ] Verify empty collections return HTTP 200 and an empty array.
- [ ] Verify POST responses contain the created record.
- [ ] Verify POST responses include a Location header.
- [ ] Verify PUT responses contain no response body.
- [ ] Verify DELETE responses contain no response body.

## 13. Files Implemented

### API Controllers

- Controllers/Api/IncomeApiController.cs
- Controllers/Api/SavingsGoalApiController.cs
- Controllers/Api/ContributionApiController.cs
- Controllers/Api/AntiforgeryApiController.cs

### Data Transfer Objects

- Models/DTOs/IncomeDto.cs
- Models/DTOs/SavingsGoalDto.cs
- Models/DTOs/SavingsContributionDto.cs

### Configuration

- Program.cs

### Documentation

- Documents/REST-API-TestPlan.md

## 14. Acceptance Criteria

The REST API assignment is considered complete when:

- [ ] All 15 required REST API endpoints are implemented.
- [ ] All three entities support CRRUD operations.
- [ ] API endpoints return JSON responses when appropriate.
- [ ] All required validation rules are implemented.
- [ ] Correct HTTP status codes are returned.
- [ ] User ownership is enforced.
- [ ] Contribution ownership is verified through savings goals.
- [ ] Missing records are handled correctly.
- [ ] Antiforgery protection is implemented.
- [ ] Database persistence is verified.
- [ ] Existing MVC functionality remains operational.
- [ ] Application builds without errors.
- [ ] All test cases have been executed.
- [ ] Test results have been documented.
- [ ] Source code contains explanatory comments.
- [ ] Changes have been committed to GitHub.
- [ ] Changes have been pushed to GitHub.
- [ ] Changes have been reviewed and accepted by teammates.

## 15. Test Execution Summary

| Category | Total Tests | Passed | Failed | Pending |
|----------|-------------|--------|--------|---------|
| Income API | 16 | 0 | 0 | 16 |
| Savings Goal API | 17 | 0 | 0 | 17 |
| Contribution API | 20 | 0 | 0 | 20 |
| Authentication and Security | 13 | 0 | 0 | 13 |
| Database Persistence | 11 | 0 | 0 | 11 |
| Total | 77 | 0 | 0 | 77 |

Note: Additional validation checklist items are tracked
separately from the 77 numbered test cases.

## 16. Known Issues and Defects

No test results have been recorded yet.

Any defects discovered during testing should be documented
using the following format:

| Defect ID | Description | Severity | Resolution | Status |
|-----------|-------------|----------|------------|--------|
| TBD | Pending testing | TBD | TBD | Pending |

## 17. Final Test Results

- Tester:
- Test Date:
- Build Status: Pending
- Income API Status: Pending
- Savings Goal API Status: Pending
- Contribution API Status: Pending
- Authentication Status: Pending
- Validation Status: Pending
- Database Persistence Status: Pending
- GitHub Submission Status: Pending
- Teammate Review Status: Pending

## 18. Conclusion

The REST API implementation is designed to provide secure
financial record management for Income, Savings Goals,
and Savings Contributions.

The API uses authenticated user ownership, data validation,
Data Transfer Objects, Entity Framework Core, and appropriate
HTTP status codes.

Successful completion of the documented test cases will
demonstrate that the REST API satisfies the functional,
validation, security, and database requirements.

Final testing status: Pending execution.
