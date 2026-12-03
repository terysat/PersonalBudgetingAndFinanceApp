# REST API Endpoints - Testing

Date Tested: December 3, 2026

## Project Information

- Project: Personal Budgeting and Finance App
- Components: Income, Savings Goals, and Savings Contributions
- Framework: ASP.NET Core .NET 10
- Database: SQLite
- ORM: Entity Framework Core
- Authentication: ASP.NET Core Identity (Cookie-Based)
- Data Format: JSON

Budget API testing is documented separately in
[Budget API Testing](Budget-API-TestPlan.md).

## Purpose

Verify that the REST API endpoints correctly perform CRRUD operations, validate submitted information, and return appropriate HTTP status codes.

## Testing Instructions

1. Run the application.
2. Log into an existing user account.
3. Press F12 to open browser Developer Tools.
4. Select the Console tab.
5. Execute the following JavaScript commands.
6. Verify the returned HTTP status codes and data.

## Antiforgery Token

Retrieve an antiforgery token for POST, PUT,
and DELETE requests.

```javascript
var tokenResponse = await fetch("/api/antiforgery");
var tokenData = await tokenResponse.json();

console.log("Antiforgery:", tokenResponse.status);
```

Expected and Actual Result: HTTP 200 OK.

## Reusable Testing Function

```javascript
async function apiTest(method, url, data, expected) {
    const headers = {
        "Content-Type": "application/json",
        [tokenData.headerName]: tokenData.requestToken
    };

    const response = await fetch(url, {
        method: method,
        headers: headers,
        body: data === null ? undefined : JSON.stringify(data)
    });

    const text = await response.text();

    let result = text;

    try {
        result = JSON.parse(text);
    } catch {
        // Response is empty or plain text.
    }

    console.log(
        response.status === expected ? "PASS" : "FAIL",
        method, url, response.status, result
    );

    if (response.status !== expected) {
        throw new Error("Unexpected status code");
    }

    return result;
}
```

## Test 1 - Read All Records

```javascript
await apiTest("GET", "/api/income", null, 200);
await apiTest("GET", "/api/savingsgoals", null, 200);
await apiTest("GET", "/api/contributions", null, 200);
```

Expected and Actual Result: HTTP 200 OK.

## Test 2 - Create Records

```javascript
var testIncome = await apiTest("POST", "/api/income", {
    incomeAmount: 500,
    incomeSource: "API Test",
    incomeDate: "2026-12-03",
    incomeDescription: "Temporary API test"
}, 201);

var testGoal = await apiTest("POST", "/api/savingsgoals", {
    goalName: "API Test Goal",
    goalAmount: 1000,
    initialAmount: 100,
    targetDate: "2027-12-31",
    goalDescription: "Temporary API test"
}, 201);

var testContribution = await apiTest("POST", "/api/contributions", {
    savingsGoalId: testGoal.savingsGoalId,
    contributionAmount: 50,
    contributionDate: "2026-12-03",
    contributionDescription: "Temporary API test"
}, 201);
```

Expected and Actual Result: HTTP 201 Created.

## Test 3 - Read Individual Records

```javascript
await apiTest("GET",
    `/api/income/${testIncome.incomeId}`, null, 200);

await apiTest("GET",
    `/api/savingsgoals/${testGoal.savingsGoalId}`, null, 200);

await apiTest("GET",
    `/api/contributions/${testContribution.savingsContributionId}`, null, 200);
```

Expected and Actual Result: HTTP 200 OK.

## Test 4 - Update Records

```javascript
await apiTest("PUT", `/api/income/${testIncome.incomeId}`, {
    incomeAmount: 750,
    incomeSource: "API Test Updated",
    incomeDate: "2026-12-03",
    incomeDescription: "Updated API test"
}, 204);

await apiTest("PUT", `/api/savingsgoals/${testGoal.savingsGoalId}`, {
    goalName: "API Test Goal Updated",
    goalAmount: 2000,
    initialAmount: 100,
    targetDate: "2027-12-31",
    goalDescription: "Updated API test"
}, 204);

await apiTest("PUT",
    `/api/contributions/${testContribution.savingsContributionId}`, {
        savingsGoalId: testGoal.savingsGoalId,
        contributionAmount: 100,
        contributionDate: "2026-12-03",
        contributionDescription: "Updated API test"
}, 204);
```

Expected and Actual Result: HTTP 204 No Content.

## Test 5 - Verify Updated Records

```javascript
await apiTest("GET",
    `/api/income/${testIncome.incomeId}`, null, 200);

await apiTest("GET",
    `/api/savingsgoals/${testGoal.savingsGoalId}`, null, 200);

await apiTest("GET",
    `/api/contributions/${testContribution.savingsContributionId}`, null, 200);
```

### Results

| Resource | Original Amount | Updated Amount |
|---|---:|---:|
| Income | $500.00 | $750.00 |
| Savings Goal | $1,000.00 | $2,000.00 |
| Contribution | $50.00 | $100.00 |

Result: PASS

## Test 6 - Invalid Data Validation

```javascript
await apiTest("POST", "/api/income", {
    incomeAmount: -100,
    incomeSource: "Invalid Test",
    incomeDate: "2026-12-03"
}, 400);

await apiTest("POST", "/api/savingsgoals", {
    goalName: "Invalid Test",
    goalAmount: -500,
    initialAmount: 0,
    targetDate: "2027-12-31"
}, 400);

await apiTest("POST", "/api/contributions", {
    savingsGoalId: testGoal.savingsGoalId,
    contributionAmount: -50,
    contributionDate: "2026-12-03"
}, 400);
```

Expected and Actual Result: HTTP 400 Bad Request.

## Test 7 - Delete Records

Delete only the temporary records created during testing.

```javascript
await apiTest("DELETE",
    `/api/contributions/${testContribution.savingsContributionId}`, null, 204);

await apiTest("DELETE",
    `/api/savingsgoals/${testGoal.savingsGoalId}`, null, 204);

await apiTest("DELETE",
    `/api/income/${testIncome.incomeId}`, null, 204);
```

Expected and Actual Result: HTTP 204 No Content.

## Test 8 - Verify Deleted Records

```javascript
await apiTest("GET",
    `/api/contributions/${testContribution.savingsContributionId}`, null, 404);

await apiTest("GET",
    `/api/savingsgoals/${testGoal.savingsGoalId}`, null, 404);

await apiTest("GET",
    `/api/income/${testIncome.incomeId}`, null, 404);
```

Expected and Actual Result: HTTP 404 Not Found.

## Test 9 - Authentication

```javascript
for (const resource of [
    "income",
    "savingsgoals",
    "contributions"
]) {
    const response = await fetch(`/api/${resource}`, {
        credentials: "omit"
    });

    console.log(resource, response.status);
}
```

Expected and Actual Result: HTTP 401 Unauthorized.

## Test Results

| Test | Income | Savings Goals | Contributions |
|---|---|---|---|
| GET All | PASS | PASS | PASS |
| GET One | PASS | PASS | PASS |
| POST | PASS | PASS | PASS |
| PUT | PASS | PASS | PASS |
| DELETE | PASS | PASS | PASS |
| Verify Updated Record | PASS | PASS | PASS |
| Negative Amount Validation | PASS | PASS | PASS |
| Verify Deleted Record | PASS | PASS | PASS |
| Unauthenticated Request | PASS | PASS | PASS |

## Additional Results

| Test | Expected Status | Actual Status | Result |
|---|---|---|---|
| Antiforgery Token Retrieval | 200 | 200 | PASS |

## HTTP Status Codes Verified

| Status Code | Description |
|---|---|
| 200 OK | Successful retrieval |
| 201 Created | Record successfully created |
| 204 No Content | Record successfully updated or deleted |
| 400 Bad Request | Invalid data rejected |
| 401 Unauthorized | Unauthenticated request rejected |
| 404 Not Found | Record does not exist |

## Conclusion

All 15 core CRRUD operations for Income, Savings Goals, and Savings Contributions passed successfully.

Additional testing confirmed negative amount validation, authentication requirements, antiforgery token retrieval, and verification of updated and deleted records.

Temporary API test records were removed after testing.

This report documents completed tests only. 
Cross-user ownership, missing antiforgery tokens, and persistence after restarting the application were not independently tested.

No application code changes were required.