# ExpenseTracker

ExpenseTracker is a web application for managing personal expenses.

The application allows users to create and manage expenses and categories,
filter expenses, and analyze spending through a dashboard with charts and
statistics.

## Features

- User registration and login
- Logout
- Password reset
- Expense CRUD operations
- Category CRUD operations
- Dashboard with expense statistics
- Filtering by date, amount, and category
- Category breakdown
- Top 5 expenses
- Monthly expense chart
- User-specific data isolation
- Responsive UI

## Tech Stack

- C#
- .NET 10
- ASP.NET Core MVC
- Razor Pages
- ASP.NET Core Identity
- Entity Framework Core
- SQLite
- Bootstrap
- Chart.js

## Authentication

Authentication is implemented using ASP.NET Core Identity.

The application supports:

- User registration
- Login and logout
- Password reset
- Protected application pages
- User-specific expenses and categories

## Dashboard

The dashboard provides an overview of the user's spending:

- Total expenses
- Expenses this month
- Category breakdown
- Top 5 expenses
- Expenses by month
- Filtering by date, amount, and category

## Project Structure

```text
ExpenseTracker.Web
├── Areas
│   └── Identity
├── Controllers
├── Data
├── Models
├── Services
├── Views
└── wwwroot
```

## Running the Project

### Requirements

- .NET 10 SDK

### Run locally

```bash
git clone https://github.com/DemoroPop/-ExpenseTracker.git
cd -ExpenseTracker/ExpenseTracker.Web
dotnet restore
dotnet run
```

Then open the local URL displayed by the application.

## Screenshots

### Home

![Home](screenshots/Home.png)

### Dashboard

![Dashboard](screenshots/dashboard.png)

### Expenses

![Expenses](screenshots/expenses.png)

### Categories

![Categories](screenshots/categories.png)

### Login

![Login](screenshots/login.png)

### Register

![Register](screenshots/register.png)

## Repository

[GitHub Repository](https://github.com/DemoroPop/-ExpenseTracker)

## Notes

This project was built as a portfolio project to practice ASP.NET Core MVC,
Entity Framework Core, authentication, CRUD operations, data filtering,
and responsive UI development.