# PersonalBudgetingAndFinanceApp
Fall 2026 | CSCI 3110 - Advanced Web Project

## Team Members
Michael Bobbitt
Terysa Brewer

## Project Overview
Our project is a personal budgeting and financing web application. The purpose of the application is to help users manage their income and expenses in one place. Users will be able to enter their income and expenses, monitor their spending, and create budgets. The application will have the ability to categorize expenses to provide users with insights of where their income ends up going and will also give tips on how to cut spending to unnecessary categories.

## Technologies Used
- C#/.NET 10
- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- Razor Views (CSHTML)
- HTML/CSS
- Bootstrap 5
- Bootstrap Icons
- Javascript/AJAX
- Git/GitHub

## Features
### User Authentication and Profiles
- User registration and login
- Secure authentication using ASP.NET Core Identity
- User Profile management
- User-Specific financial information
### Dashboard
- View an overview of financial information
- Display total income and expenses
- View current financial balance
- Navigate to financial management features
### Income Management
- Add income
- View income history
- Edit and delete income
### Expense Management
- Add expenses
- View expense history
- Edit and delete expenses
- Assign expenses to categories
- Track spending
### Category Management
- Create custom spending categories
- View and edit categories
- Organize expenses by category
### Budget Management
- Create monthly budgets
- Set expected income
- Assign spending categories to budgets
- Set budget amoubnts for individual categories
- Edit and delete budgets
### Savings Goals and Contributions
- Create personal savings goals
- Set target savings amounts
- Record savings contributions
- Monitor progress toward savings targets
## Project Architecture

### MVC Design Pattern

### Respository Pattern

### Database Design and Relationships

## REST API & AJAX

### API Endpoints

### AJAX Functionality

## Installation & Setup

### Prerequisites

### Clone the Repository

### Database Setup

### Run the Application

## How to Use the Application

## Project Requirements

## Future Improvements
- Creation of different accounts, such as:
    - Guest user, no sign in required, but only has access to "view only" budget progress dashboards, and has to be invited by a budget owner
    - Co-budget user, for users such as budget owner spouses, has access to most features than a "normal" application user, but has to be invited by the budget owner
- Ability to add recurring expenses and income
- Ability to copy over "default" budgets into new months, so same amounts for categories don't have to be entered everytime
- More admin responsibilities:
    - Show user last login
    - Delete "inactive" user accounts
    - Password resets for users
