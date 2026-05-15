# WorkSphere WPF Employee Management System

A modern desktop Employee Management System built using **WPF**, **C#**, **.NET 8**, **MVVM Architecture**, and **SQL Server**.

This project demonstrates professional desktop application development skills including CRUD operations, asynchronous programming, data binding, reusable styling, and clean architecture.

---

# Features

## Authentication
- Login screen
- Username and password validation
- Simple authentication flow

## Dashboard
- Total employees count
- Total departments count
- Real-time dashboard statistics

## Employee Management
- Add employee
- Edit employee
- Delete employee
- Search employee
- Filter by department

## UI Features
- Modern WPF UI
- Reusable styles using ResourceDictionary
- DataGrid integration
- Dialog windows
- Responsive layouts
- Professional form validation

## Technical Features
- MVVM architecture
- SQL Server integration
- Async/Await database operations
- ObservableCollection
- ICommand implementation
- Repository and service layer
- Exception handling
- Data binding

---

# Technologies Used

- WPF
- XAML
- C#
- .NET 8
- SQL Server
- MVVM Pattern
- ADO.NET
- Async/Await

---

# Project Structure

```text
WorkSphere.Desktop
│
├── Commands
├── Helpers
├── Models
├── Resources
├── Services
├── ViewModels
├── Views
└── Repository
```

---

# Database Schema

## Employees Table

| Column | Type |
|---|---|
| Id | int |
| FirstName | nvarchar |
| LastName | nvarchar |
| Email | nvarchar |
| Department | nvarchar |
| Designation | nvarchar |
| Salary | decimal |
| JoiningDate | datetime |

---

# SQL Table Script

```sql
CREATE TABLE Employees
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    Email NVARCHAR(200),
    Department NVARCHAR(100),
    Designation NVARCHAR(100),
    Salary DECIMAL(18,2),
    JoiningDate DATETIME
)
```

---

# Screenshots

## Login Screen
Modern login interface with validation.
<img width="331" height="360" alt="image" src="https://github.com/user-attachments/assets/fe79d405-b840-44ea-af7a-8faf4bcb2c48" />

## Dashboard
Real-time employee statistics dashboard.
<img width="978" height="595" alt="image" src="https://github.com/user-attachments/assets/1ba66289-3c6c-47b3-ae24-27acaccf8ec4" />


## Employee Management
CRUD operations with DataGrid.
<img width="987" height="589" alt="image" src="https://github.com/user-attachments/assets/21d3a26b-764d-449c-bce7-0e92593669d8" />
<img width="989" height="600" alt="image" src="https://github.com/user-attachments/assets/95f9f154-5cb1-4586-adae-9039e572968f" />


## Search & Filter
Live employee filtering system.
<img width="983" height="581" alt="image" src="https://github.com/user-attachments/assets/4e04fb62-0fdd-41cc-8eea-b11a5d994982" />

---

# How to Run Project

## Step 1
Clone repository:

```bash
git clone https://github.com/MadhuriKamble21/WorkSphere-WPF.git
```

## Step 2
Open solution in Visual Studio 2022.

## Step 3
Update SQL Server connection string inside:

```text
DatabaseService.cs
```

## Step 4
Create database and Employees table.

## Step 5
Run application using:

```text
F5
```

---

# Learning Highlights

This project helped in understanding:

- WPF desktop application development
- MVVM architecture
- SQL Server CRUD operations
- Async programming
- Data binding
- Resource dictionaries
- Repository pattern
- Professional UI design

---

# Future Improvements

- Role-based authentication
- Dark mode
- Export to Excel/PDF
- Pagination
- Employee profile image upload
- Charts and analytics
- Dependency Injection
- Unit testing

---

# Author

Madhuri Kamble

GitHub:
https://github.com/MadhuriKamble21

---

