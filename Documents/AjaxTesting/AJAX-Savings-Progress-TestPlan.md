
# AJAX Feature 2 - Savings Progress Updates

## Objective

Use JavaScript fetch to refresh savings progress
without reloading the entire page.

## Implementation

- Created the ProgressData controller endpoint.
- Created a reusable Razor partial view.
- Added a JavaScript fetch request.
- Added a Refresh Progress button.
- Added loading and success messages.
- Added failed request handling.
- Added empty-result handling.
- Added request timeout handling.
- Prevented duplicate requests.
- Protected authenticated user data.

## Test 1 - Successful AJAX Request

Steps:
1. Sign into the application.
2. Navigate to Savings Progress.
3. Click Refresh Progress.
4. Open the browser Network tab.

Expected:
- GET /SavingsProgress/ProgressData
- HTTP 200 response.
- Savings information updates.
- No full page reload.

Result: Pending

## Test 2 - Updated Savings Contribution

Sample Data:
- Goal Name: Emergency Fund
- Goal Amount: $1,000
- Initial Amount: $100
- First Contribution: $150
- Additional Contribution: $100

Steps:
1. Open Savings Progress.
2. Open another browser tab.
3. Record the additional contribution.
4. Return to Savings Progress.
5. Click Refresh Progress.

Expected:
- Total Contributed: $250
- Total Saved: $350
- Remaining Amount: $650
- Percent Complete: 35%

Result: Pending

## Test 3 - Edit Contribution

Steps:
1. Edit an existing contribution.
2. Return to Savings Progress.
3. Click Refresh Progress.

Expected:
- Contribution total updates.
- Remaining amount updates.
- Completion percentage updates.

Result: Pending

## Test 4 - Delete Contribution

Steps:
1. Delete an existing contribution.
2. Click Refresh Progress.

Expected:
- Contribution count decreases.
- Total saved decreases.
- Progress percentage updates.

Result: Pending

## Test 5 - Completed Savings Goal

Steps:
1. Record enough contributions to reach the target.
2. Click Refresh Progress.

Expected:
- Completed status.
- Remaining amount is zero.
- Progress bar displays 100%.

Result: Pending

## Test 6 - Exceeded Savings Goal

Steps:
1. Record contributions above the target.
2. Click Refresh Progress.

Expected:
- Completed status.
- Actual percentage may exceed 100%.
- Progress bar remains capped at 100%.
- Excess savings amount is displayed.

Result: Pending

## Test 7 - Empty Savings Goals

Steps:
1. Sign into an account without savings goals.
2. Navigate to Savings Progress.
3. Click Refresh Progress.

Expected:
- No Savings Goals Yet message.
- Add Your First Savings Goal button.
- No application error.

Result: Pending

## Test 8 - No Contributions

Steps:
1. Create a goal without contributions.
2. Open Savings Progress.
3. Click Refresh Progress.

Expected:
- Initial amount is included in total saved.
- Contribution total is zero.
- No contributions message is displayed
  when the goal is not already completed.

Result: Pending

## Test 9 - Loading State

Steps:
1. Open browser developer tools.
2. Select the Network tab.
3. Enable network throttling.
4. Click Refresh Progress.

Expected:
- Loading savings progress message.
- Refresh button temporarily disabled.
- Button enabled after completion.

Result: Pending

## Test 10 - Failed Network Request

Steps:
1. Open browser developer tools.
2. Select the Network tab.
3. Enable Offline mode.
4. Click Refresh Progress.

Expected:
- Network error message.
- Existing savings values remain visible.
- Refresh button becomes available again.

Result: Pending

## Test 11 - Expired Session

Steps:
1. Open Savings Progress.
2. Sign out using another browser tab.
3. Return to Savings Progress.
4. Click Refresh Progress.

Expected:
- Session expiration message.
- Login page does not replace savings content.

Result: Pending

## Test 12 - Duplicate Requests

Steps:
1. Enable network throttling.
2. Click Refresh Progress repeatedly.

Expected:
- Only one refresh request is active.
- Refresh button remains disabled while loading.

Result: Pending

## Test 13 - User Data Isolation

Steps:
1. Sign into the first account.
2. Refresh savings progress.
3. Sign out and sign into another account.
4. Open and refresh Savings Progress.

Expected:
- Each user sees only their own savings goals.
- No other user's financial information is returned.

Result: Pending

## Test 14 - Request Timeout

Steps:
1. Simulate a response taking over 15 seconds.
2. Click Refresh Progress.

Expected:
- Request is canceled.
- Timeout message is displayed.
- Previous savings information remains visible.
- Refresh button becomes available again.

Result: Pending

## Final Acceptance Criteria

- [ ] AJAX endpoint returns updated progress.
- [ ] Savings values update without page reload.
- [ ] Progress percentages update correctly.
- [ ] Progress bars update correctly.
- [ ] Loading state works.
- [ ] Failed requests are handled.
- [ ] Empty results are handled.
- [ ] User data remains protected.
- [ ] Application builds successfully.
- [ ] Manual tests completed.
- [ ] Changes committed.
- [ ] Changes pushed to GitHub.
