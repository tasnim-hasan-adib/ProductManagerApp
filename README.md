# ProductManagerApp

A C# Windows Forms (.NET Framework 4.7.2) inventory CRUD application with an MSSQL (LocalDB) backend, salted SHA-256 authentication, and role-based access control.

Built for **AIUB CSC 2210 – Object-Oriented Programming 2 (C#)** Final-Term Lab Assignment.

## Features

- **Authentication (Sign-Up & Sign-In)**
  - Unique user registration and credential validation against MSSQL.
  - Passwords hashed with salted SHA-256 (`salt:hash`) — no plain text stored.
  - Support for logging out and returning to the login screen.
- **Role-Based Access Control**
  - **Admin:** Full CRUD operations (Create, Read, Update, Delete) on products, live search/filter, and **Inventory Value** KPI card.
  - **Staff (default for new sign-ups):** Browse/search inventory, **Update Stock Quantity** only (name, category, and price locked), Add/Delete disabled, and **Categories** KPI card.
- **CRUD with DataGridView**
  - Create new records and auto-refresh the grid.
  - Read and filter records live via search.
  - Update selected row values in MSSQL and refresh.
  - Delete records with a `MessageBox` confirmation dialog.
- **Database & Security**
  - Parameterized SQL queries (`SqlParameter`) on every query to prevent SQL injection.
  - Input validation and `try/catch` error handling throughout.
  - Runnable `database_setup.sql` script with schema and sample data.

## Demo Accounts

| Role  | Username | Password   | Permissions |
|-------|----------|------------|-------------|
| Admin | `admin`  | `admin123` | Full CRUD + Inventory Value KPI |
| Staff | `sadia`  | `pass1234` | Search + Update Stock Quantity + Categories KPI |

## Tech Stack

- **Language & Framework:** C# / Windows Forms (`.NET Framework 4.7.2`)
- **Database:** Microsoft SQL Server (`(localdb)\MSSQLLocalDB`) / SSMS
- **UI:** Custom dark-slate (`#0F172A`) and indigo (`#4F46E5`) WinForms theme (no third-party NuGet packages)

## Setup Instructions

1. **Database Setup**
   - Open SQL Server Management Studio (SSMS) and connect to `(localdb)\MSSQLLocalDB`.
   - Open and execute `database_setup.sql` to create `ProductManagerDB`, the `Users` and `Products` tables, and sample data.
2. **Run the Application**
   - Open `ProductManagerApp.sln` in Visual Studio.
   - Verify the connection string in `ProductManagerApp/App.config` points to `(localdb)\MSSQLLocalDB` with database `ProductManagerDB`.
   - Press **F5** (or **Start**) to build and run.

## Project Structure

```text
├── ProductManagerApp.sln
├── database_setup.sql
├── README_SETUP.txt
├── OOP2_Final_Lab_Task_Submission.pdf
└── ProductManagerApp/
    ├── App.config
    ├── DbConfig.cs
    ├── LoginForm.cs / LoginForm.Designer.cs
    ├── MainForm.cs / MainForm.Designer.cs
    ├── SignUpForm.cs / SignUpForm.Designer.cs
    ├── ProductManagerApp.csproj
    ├── Program.cs
    └── Properties/AssemblyInfo.cs
