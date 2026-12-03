# AJAX Feature 2 - Savings Progress Updates

Date Tested: December 3, 2026

## Objective

Use JavaScript Fetch API to refresh savings progress without reloading the entire page.

## Implementation

- ProgressData controller endpoint.
- Reusable Razor partial view.
- JavaScript Fetch API request.
- Refresh Progress button.
- Loading and success messages.
- Failed request handling.
- Authenticated user access.

## Test 1 - Successful AJAX Request

### Instructions
1. Log into the application.
2. Navigate to Savings Progress.
3. Press F12 to open browser Developer Tools.
4. Select Network and the Fetch/XHR filter.
5. Click Refresh Progress within the application.
6. Select the ProgressData request.
7. Open the Response tab.

### Results
- GET /SavingsProgress/ProgressData
- HTTP 200 OK response.
- HTML returned from the partial view.
- Success message displayed.
- No full page reload.

Result: PASS

## Test 2 - Updated Savings Contribution

### Instructions
1. Keep the Savings Progress page open.
2. Open the application in another browser tab.
3. Add a $100 contribution to the Emergency Fund.
4. Return to Savings Progress.
5. Click Refresh Progress within the application.

### Results

| Value | Before | After |
|---|---:|---:|
| Target Amount | $9,000.00 | $9,000.00 |
| Initial Amount | $100.00 | $100.00 |
| Total Contributed | $900.01 | $1,000.01 |
| Total Saved | $1,000.01 | $1,100.01 |
| Remaining Amount | $7,999.99 | $7,899.99 |
| Percent Complete | 11.11% | 12.22% |
| Contribution Count | 2 | 3 |

Result: PASS

## Test 3 - Completed Savings Goal Display

An existing completed savings goal was displayed with a completed status and 100% progress.

Result: PASS

## Test 4 - Network Failure Recovery

### Instructions
1. Open Developer Tools and select Network.
2. Change No throttling to Offline.
3. Click Refresh Progress.
4. Verify that the request fails.
5. Change Offline back to No throttling.
6. Click Refresh Progress again.

### Results
- Network request failed while offline.
- Application remained functional.
- HTTP 200 response returned after reconnecting.
- Savings information successfully updated.

Result: PASS

The user-facing error message during the network failure was not independently verified.

## Test Summary

| Test | Result |
|---|---|
| Successful AJAX request | PASS |
| HTTP 200 response | PASS |
| Partial HTML response | PASS |
| Dynamic savings updates | PASS |
| Savings calculations | PASS |
| Completed goal display | PASS |
| Success message | PASS |
| No full page reload | PASS |
| Network failure recovery | PASS |

## Conclusion

The core Savings Progress AJAX functionality was successfully tested using browser Developer Tools.

Savings information was dynamically updated through a Razor partial view without a full page reload.

This report documents completed tests only. 
Additional edge-case and security testing was outside the scope of this testing session.

No application code changes were required.