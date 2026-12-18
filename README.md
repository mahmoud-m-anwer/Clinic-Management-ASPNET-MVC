# Clinic Management System (ASP.NET Core MVC)

<p align="center">
  <img src="docs/clinic-doctors.jpg" alt="Clinic Management System Doctors View" width="760" />
</p>

A full-stack **ASP.NET Core MVC (.NET 10)** web application for managing clinic departments, doctors, patients, and treatments using **Entity Framework Core** and **SQL Server**.

Built as part of the **ITI — Web Development using .NET (144 hrs)** training program.

---

## Features

- **Department Management:** Create, list, view details (including assigned doctors), edit, and delete departments.
- **Doctor Management:** Full CRUD with department assignment (`ForeignKey`) and server/client validation (`DataAnnotations`).
- **Patient Management:** Track patient demographics and medical conditions with CRUD views.
- **Treatment Records:** Link doctors and patients with diagnosis records (`Treatment` join entity) and safe cascade cleanup on deletion.
- **Responsive UI:** Razor Views styled with Bootstrap 5 and client-side jQuery validation.

---

## Data Model

- `Department` `1 ── *` `Doctor`
- `Doctor` `1 ── *` `Treatment` `* ── 1` `Patient`

Key entities in `DoctorDepartmentData/Models/`:
- `Department.cs` (`DepartmentID`, `DepartmentName`, `Description`)
- `Doctor.cs` (`DoctorID`, `Name`, `Age`, `Email`, `Phone`, `Salary`, `DepartmentID`)
- `Patient.cs` (`PatientID`, `Name`, `Age`, `Gender`, `Disease`)
- `Treatment.cs` (`TreatmentID`, `DoctorID`, `PatientID`, `Diagnosis`)

---

## Tech Stack

- **Framework:** ASP.NET Core MVC (`.NET 10`)
- **ORM:** Entity Framework Core `10.0.0` (`Microsoft.EntityFrameworkCore.SqlServer`)
- **Database:** Microsoft SQL Server / LocalDB
- **Frontend:** Razor Views (`.cshtml`), Bootstrap, jQuery Validation

---

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/mahmoud-m-anwer/Clinic-Management-ASPNET-MVC.git
   cd Clinic-Management-ASPNET-MVC/DoctorDepartmentData
   ```

2. **Configure the SQL Server connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DoctorDepartmentDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Create the database & apply migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```
