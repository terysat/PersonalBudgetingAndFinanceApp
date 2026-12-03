# Budget REST API Testing

Date Tested: December 3, 2026

## Purpose
Verify that the Budget API supports CRRUD operations, data validation, duplicate budget prevention, and authentication.

## API Endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/budgets` | Retrieve all budgets |
| GET | `/api/budgets/{id}` | Retrieve one budget |
| POST | `/api/budgets` | Create a budget |
| PUT | `/api/budgets/{id}` | Update a budget |
| DELETE | `/api/budgets/{id}` | Delete a budget |
| GET | `/api/budgets/{id}/progress` | Retrieve budget progress |
| GET | `/api/antiforgery` | Retrieve an antiforgery token |

## Testing Instructions

1. Run the application.
2. Log in to an existing user account.
3. Press F12 to open browser Developer Tools.
4. Select the Console tab.
5. Run each of the following tests in order.
6. Remain on the same page throughout testing.

## Test 1: Read All Budgets

```javascript
var response = await fetch("/api/budgets");
var budgets = await response.json();
console.log(response.status, budgets);
```

Expected Result: HTTP 200 OK with a JSON collection of budgets.

## Test 2: Read One Budget

Use an existing BudgetId returned from Test 1.
BudgetId 9 was used during testing.

```javascript
var response = await fetch("/api/budgets/9");
console.log(response.status, await response.json());
```

Expected Result: HTTP 200 OK with the requested budget.

## Test 3: Retrieve Antiforgery Token

```javascript
var response = await fetch("/api/antiforgery");
var tokenData = await response.json();

var headers = {
    "Content-Type": "application/json",
    [tokenData.headerName]: tokenData.requestToken
};

console.log(response.status);
```

Expected Result: HTTP 200 OK.

The antiforgery token is required for POST, PUT, and DELETE requests because the application uses cookie-based authentication.

## Test 4: Create Budget

Select a month and year that do not already have a budget.
March 2027 was used during testing.

```javascript
var response = await fetch("/api/budgets", {
    method: "POST",
    headers: headers,
    body: JSON.stringify({
        month: "March",
        year: 2027,
        expectedIncome: 3000
    })
});

var testBudget = await response.json();
console.log(response.status, testBudget);
```

Expected Result: HTTP 201 Created.

Only continue if the temporary budget was successfully created.

## Test 5: Update Budget

```javascript
var response = await fetch(
    `/api/budgets/${testBudget.budgetId}`, {
        method: "PUT",
        headers: headers,
        body: JSON.stringify({
            month: testBudget.month,
            year: testBudget.year,
            expectedIncome: 4000
        })
    }
);

console.log(response.status);
```

Expected Result: HTTP 204 No Content.

### Verify Updated Budget

```javascript
var response = await fetch(
    `/api/budgets/${testBudget.budgetId}`
);

console.log(response.status, await response.json());
```

Expected Result: HTTP 200 OK with an expected income of $4,000.

## Test 6: Invalid Data Validation

```javascript
var response = await fetch("/api/budgets", {
    method: "POST",
    headers: headers,
    body: JSON.stringify({
        month: "InvalidMonth",
        year: 2027,
        expectedIncome: 3000
    })
});

console.log(response.status, await response.text());
```

Expected Result: HTTP 400 Bad Request.

## Test 7: Duplicate Budget Prevention

Attempt to update the temporary budget to a month and year that already belong to another existing budget.

December 2026 is used in the example below.

```javascript
var response = await fetch(
    `/api/budgets/${testBudget.budgetId}`, {
        method: "PUT",
        headers: headers,
        body: JSON.stringify({
            month: "December",
            year: 2026,
            expectedIncome: 4000
        })
    }
);

console.log(response.status, await response.text());
```

Expected Result: HTTP 409 Conflict.

## Test 8: Delete Budget

Delete only the temporary budget created during testing.

```javascript
var response = await fetch(
    `/api/budgets/${testBudget.budgetId}`, {
        method: "DELETE",
        headers: headers
    }
);

console.log(response.status);
```

Expected Result: HTTP 204 No Content.

## Test 9: Verify Deleted Budget

```javascript
var response = await fetch(
    `/api/budgets/${testBudget.budgetId}`
);

console.log(response.status);
```

Expected Result: HTTP 404 Not Found.

## Test 10: Unauthorized Access

```javascript
var response = await fetch("/api/budgets", {
    credentials: "omit"
});

console.log(response.status);
```

Expected Result: HTTP 401 Unauthorized.

## Test 11: Budget Progress

```javascript
var response = await fetch("/api/budgets/9/progress");
console.log(response.status, await response.json());
```

Expected Result: HTTP 200 OK with JSON data containing budget progress, actual spending, remaining amounts, and percentages.

Additional testing instructions are available in the
[Budget Progress AJAX Test Plan](AjaxTesting/BudgetProgress-Testing.md).

## Test Results

| Test | Expected Status | Actual Status | Result |
|---|---|---|---|
| Read All Budgets | 200 | 200 | PASS |
| Read One Budget | 200 | 200 | PASS |
| Retrieve Antiforgery Token | 200 | 200 | PASS |
| Create Budget | 201 | 201 | PASS |
| Update Budget | 204 | 204 | PASS |
| Verify Updated Budget | 200 | 200 | PASS |
| Invalid Data Validation | 400 | 400 | PASS |
| Duplicate Budget Prevention | 409 | 409 | PASS |
| Delete Budget | 204 | 204 | PASS |
| Verify Deleted Budget | 404 | 404 | PASS |
| Unauthorized Access | 401 | 401 | PASS |
| Budget Progress | 200 | 200 | PASS |

## Conclusion

All Budget API operations tested successfully. 
The API correctly handled valid requests, rejected invalid data, prevented duplicate monthly budgets, and rejected unauthenticated requests.

Temporary API test records were removed after testing. No application code changes were required.