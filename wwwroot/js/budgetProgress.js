import { BudgetRepository } from "./BudgetRepository.js";

// The API's address comes from the view through a data attribute.
const app = document.querySelector("#budgetProgressApp");
const repo = new BudgetRepository(app.dataset.apiBase);

// Get the budget ID and HTML elements
const budgetId = app.dataset.budgetId;

const progressButton = document.querySelector("#loadBudgetProgress");
const progressRows = document.querySelector("#budgetProgressRows");
const progressMessage = document.querySelector("#budgetProgressMessage");

// Read budget progress: GET /api/budgets/{id}/progress
// (Module scripts run after the DOM is parsed, so the page is ready here.)
loadBudgetProgress();

async function loadBudgetProgress() {
    progressButton.disabled = true;
    progressMessage.textContent = "Loading budget progress...";

    try {
        // AJAX: Get budget progress from the REST API
        const budget = await repo.readProgress(budgetId);

        // Clear previous results
        progressRows.replaceChildren();

        // Check whether the budget has assigned categories
        if (budget.categoryProgress.length === 0) {
            progressMessage.textContent =
                "No categories have been assigned to this budget.";
            return;
        }

        // Display each category's spending progress
        budget.categoryProgress.forEach(category => addProgressRow(category));

        progressMessage.textContent = "Budget progress updated!";

    } catch (err) {
        showError(err.message);
    } finally {
        progressButton.disabled = false;
    }
}

// Refresh budget progress when the button is clicked
progressButton.addEventListener("click", loadBudgetProgress);


// ---------- Helpers ----------

// Add a category's spending progress to the table
function addProgressRow(category) {
    const row = document.createElement("tr");

    // Add the category information
    addCell(row, category.categoryName);
    addCell(row, formatCurrency(category.budgetAmount));
    addCell(row, formatCurrency(category.actualSpent));

    // Display the remaining amount
    const remainingCell = addCell(row, formatCurrency(category.remaining));

    if (category.remaining < 0) {
        remainingCell.className = "text-danger";
    }

    // Create the progress bar cell
    const progressCell = document.createElement("td");

    const progress = document.createElement("div");
    progress.className = "progress";

    const progressBar = document.createElement("div");

    // Display red if over budget, green otherwise
    progressBar.className = category.remaining < 0
        ? "progress-bar bg-danger"
        : "progress-bar";

    if (category.remaining >= 0) {
        progressBar.style.backgroundColor = "var(--primary-blue)";
    }

    // Limit the progress bar width to 100%
    const percentage = Number(category.percentage);

    // Check whether the category has a $0 spending limit
    const zeroBudget = Number(category.budgetAmount) === 0;

    // Display a full progress bar if spending exceeds a $0 budget
    const barWidth = zeroBudget && category.actualSpent > 0
        ? 100
        : Math.min(100, Math.max(0, percentage));

    progressBar.style.width = `${barWidth}%`;
    progressBar.setAttribute("role", "progressbar");
    progressBar.setAttribute("aria-valuenow", barWidth);
    progressBar.setAttribute("aria-valuemin", "0");
    progressBar.setAttribute("aria-valuemax", "100");

    // Display the percentage spent
    const percentageLabel = document.createElement("small");

    percentageLabel.textContent = zeroBudget
        ? (category.actualSpent > 0
        ? "Over budget (no spending allowed)"
        : "No spending allowed")
        : `${percentage.toFixed(1)}% spent`;

    progress.appendChild(progressBar);
    progressCell.append(progress, percentageLabel);
    row.appendChild(progressCell);

    // Add the completed row to the table
    progressRows.appendChild(row);
}

// Add a table cell with text
function addCell(row, value) {
    const cell = document.createElement("td");
    cell.textContent = value;
    row.appendChild(cell);
    return cell;
}

// Format amounts as currency
function formatCurrency(amount) {
    return Number(amount).toLocaleString("en-US", {
        style: "currency",
        currency: "USD"
    });
}

// Display an error message
function showError(message) {
    console.error(message);
    progressMessage.textContent = `Could not load budget progress: ${message}`;
}
