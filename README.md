# BudgetTracker (PersonalBudgetingAndFinanceApp)
Fall 2026 | CSCI 3110 - Advanced Web Project

## Team Members
- Michael Bobbitt
- Terysa Brewer

## Project Proposal
The original project proposal, including the preliminary UML class diagram, is available below.

- [Original Project Proposal](Documents/Project%20Proposal.docx)

### Project Overview
BudgetTracker is a personal budgeting and finance web application. The purpose of the application is to help users manage their income, expenses, budgets, and savings goals in one place. The application allows users to categorize expenses, monitor spending habits, and receive insights on where they can reduce unnecessary spending.

### Target Users
BudgetTracker is intended for individuals who want to better manage their personal finances, particularly college students, working adults, and individuals who are new to budgeting. The application is designed for users who want a simple and organized way to track their finances without needing extensive financial or technical knowledge.

### Technologies Used

#### Styling/Frontend
- **Razor Views (CSHTML):** Dynamically display application data.
- **HTML/CSS:** Structure and style the user interface.
- **Bootstrap:** Provide consistent styling and responsive layouts.
- **Bootstrap Icons:** Provide recognizable icons throughout the application.
- **JavaScript:** Provide interactive client-side functionality.
- **AJAX / Fetch API:** Retrieve and update information without reloading the entire page.
- **Chart.js:** Visualize financial data using charts.

#### Application/Backend
- **C#/.NET 10:** Primary programming language and development platform.
- **ASP.NET Core MVC:** Separate application data, presentation, and logic.
- **Entity Framework Core:** Manage database operations, relationships, and migrations.
- **ASP.NET Core Identity:** Manage user registration, password hashing, cookie-based authentication, and role-based authorization.
- **SQLite:** Store application data in a relational database.

#### Development
- **Visual Studio Code:** Develop and debug the application.
- **Git/GitHub:** Manage version control, development branches, and team collaboration.

## Features
- **User Accounts:** Register, log in, log out, and manage personal profiles.
- **Dashboard:** View total income, expenses, current balance, and financial information.
- **Income Management:** Add, view, edit, and delete income records.
- **Expense Management:** Add, view, edit, delete, and categorize expenses.
- **Category Management:** Create and manage spending categories.
- **Budget Management:** Create monthly budgets and assign spending limits to categories.
- **Budget Progress:** Compare actual spending against budgeted amounts and identify overspending.
- **Savings Goals:** Create savings goals, record contributions, and monitor progress.
- **Spending Summary:** View and filter financial summaries and visualizations.
- **Spending Insights:** Receive personalized spending insights and recommendations.
- **Administrator:** View registered application users through role-based authorization.

## Project Architecture

### Project Layout

| Path | Purpose |
|---|---|
| `Controllers/` | Handles MVC requests and application logic. |
| `Controllers/Api/` | Contains REST API controllers. |
| `Models/Entities/` | Contains database entity classes. |
| `Models/ViewModels/` | Organizes data needed by views and selected application requests. |
| `Models/DTOs/` | Transfers selected data between API clients and the application. |
| `Views/` | Contains Razor views for the user interface. |
| `Services/` | Contains repositories, services, and the database context. |
| `Areas/Identity/` | Contains user authentication and account management pages. |
| `Migrations/` | Contains Entity Framework Core database migrations. |
| `wwwroot/` | Contains CSS, JavaScript, and other static files. |
| `Documents/` | Contains project documentation and testing plans. |
| `Data/` | Contains the SQLite database. |
| `Program.cs` | Configures application services, authentication, and routing. |
| `appsettings.json` | Contains application configuration and database connection settings. |

### Design Patterns
- **MVC Pattern:** Separates application data, user interface, and controller logic.
- **Repository Pattern:** Separates database operations from controller logic.
- **Dependency Injection:** Provides controllers with their required repositories and services.
- **ViewModels:** Combine and organize information needed by individual views, such as dashboards, progress reports, and user profiles.
- **Data Transfer Objects (DTOs):** Control the data transferred through REST API requests and responses.

### Database Design

The application uses eight primary entities:

| Entity | Purpose |
|---|---|
| User | Stores user account and profile information. |
| Income | Stores income records. |
| Expense | Stores expense records. |
| Category | Stores spending categories. |
| Budget | Stores monthly budgets. |
| BudgetCategory | Stores budget allocations for individual categories. |
| SavingsGoal | Stores personal savings goals. |
| SavingsContribution | Stores contributions toward savings goals. |

The database includes one-to-many and many-to-many relationships. The many-to-many relationship between Budget and Category is implemented through the BudgetCategory join entity using a composite primary key.

## REST API & AJAX

### REST API

| Resource | Base URL |
|---|---|
| Budget | `/api/budgets` |
| Income | `/api/income` |
| Savings Goal | `/api/savingsgoals` |
| Savings Contribution | `/api/contributions` |

Each resource supports the following CRRUD operations:

| HTTP Method | Route | Operation |
|---|---|---|
| GET | `/api/{resource}` | Read all records |
| GET | `/api/{resource}/{id}` | Read one record |
| POST | `/api/{resource}` | Create a record |
| PUT | `/api/{resource}/{id}` | Update a record |
| DELETE | `/api/{resource}/{id}` | Delete a record |

Additional endpoints:
- `GET /api/budgets/{id}/progress`
- `GET /api/antiforgery`

API endpoints require cookie-based authentication and validate user ownership of financial records. POST, PUT, and DELETE requests also require an antiforgery token passed through the `RequestVerificationToken` request header.

### AJAX Functionality
- **Budget Progress:** Retrieves budget progress, actual spending, remaining amounts, and progress percentages using
  `GET /api/budgets/{id}/progress`.

  Testing instructions are available below

  [Budget Progress Testing](Documents/AjaxTesting/BudgetProgress-Testing.md)

- **Savings Progress:** Retrieves and updates savings goal progress using a partial view returned by
  `GET /SavingsProgress/ProgressData`.

  Testing instructions are available below

  [Savings Progress Testing](Documents/AjaxTesting/AJAX-Savings-Progress-TestPlan.md)

Both features use AJAX to update information without requiring a full page reload.

## Accessibility Principles Followed

The application incorporates the four main accessibility principles: Perceivable, Operable, Understandable, and Robust (POUR).

- **Perceivable:** Consistent visual styling, readable text, descriptive chart labels, and numerical values displayed alongside progress bars.
- **Operable:** Consistent navigation, responsive layouts, keyboard-accessible form controls, and visible input focus indicators.
- **Understandable:** Descriptive form labels, clear instructions, validation messages, consistent page layouts, and deletion confirmation pages.
- **Robust:** Semantic HTML elements and ARIA attributes, including accessible chart labels, progress bar values, and live status messages for dynamically updated content.

These principles were incorporated throughout development to improve usability and accessibility. Formal WCAG compliance testing has not been performed.

## Getting Started

### Prerequisites
- .NET 10 SDK
- Visual Studio Code or another compatible IDE
- Git
- Entity Framework Core CLI tools

Install the Entity Framework Core CLI tools if needed:

```bash
dotnet tool install --global dotnet-ef --version 10.0.14
```

### 1. Open the Project

Clone the GitHub repository or extract the submitted ZIP file.

Open the project folder containing `PersonalBudgetingAndFinanceApp.csproj` and restore the required packages:

```bash
dotnet restore
```

### 2. Set Up the Database

Ensure the `Data` folder exists in the project directory.

Apply the database migrations:

```bash
dotnet ef database update
```

The application uses the SQLite database `Data/BudgetApp.db`.

### 3. Run the Application

```bash
dotnet run --launch-profile http
```

Open the application at:

http://localhost:5081

### 4. Using the Application
1. Register and log in to an account.
2. Create spending categories.
3. Add income and expenses.
4. Create budgets and assign category spending limits.
5. Create savings goals and record contributions.
6. Review budget progress, savings progress, spending summaries, and spending insights.

## Testing

The application was presented and demonstrated in class. Testing plans are available in the `Documents/` folder.

Both AJAX features and all four REST API resources were successfully tested using browser Developer Tools.

All 20 core CRRUD operations passed, along with additional tests for invalid data, duplicate budget prevention, authentication, and verification of updated and deleted records.

## Future Improvements
- Guest users with invited, read-only access to budget progress.
- Co-budget users, such as spouses, with access to shared budgeting features.
- Recurring income and expenses.
- Ability to copy existing budget allocations into new monthly budgets.
- Additional administrator functionality:
  - View user last login.
  - Manage inactive user accounts.
  - Reset user passwords.

## AI Disclosure

[View AI Disclosure Document](Documents/AI%20Disclosure.docx)