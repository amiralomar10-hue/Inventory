# Multi-Branch Inventory Management System (Inventory)

A centralized desktop enterprise system built with **C# (.NET Framework 4.8)**, **Windows Forms**, **ADO.NET**, and **SQL Server** using a strict **3-Tier Architecture**. Designed to manage multi-branch stock operations, Role-Based Access Control (RBAC), branch-scoped workflows, atomic inventory movements, and full operational audit trails.

---

## Architecture & Engineering Highlights

- **3-Tier Layered Architecture:**
  - **Presentation Layer (PL):** Modern Windows Forms UI built with `ReaLTaiizor` and `FontAwesome.Sharp` (v6.6), featuring standardized `ComboBox` reason controls in `frmAddStockAdjustment` and `frmAddSaleReturn` and branch-level scoping for `BranchManager` users.
  - **Business Logic Layer (BLL):** Encapsulates domain rules, permission enforcement via `clsPermissionGuard`, stock availability checks, session propagation (`clsGlobalSession`), and workflow validations.
  - **Data Access Layer (DAL):** Pure **ADO.NET** implementation communicating exclusively with **SQL Server Stored Procedures** (no inline SQL), including actor-aware user management (`clsUsersData`).
- **Database Engineering:**
  - Normalized **19-table** relational schema.
  - **83 Stored Procedures** handling CRUD operations, reporting queries, and transactional workflows.
  - Atomic multi-step operations protected by `TRY...CATCH` transactions, `SP_AddNewErrorLog`, `THROW` error propagation, and **Table-Valued Parameters (TVPs)** for bulk invoice/return line items.
- **Security & Auditing:**
  - Role-Based Access Control (**RBAC**) with branch scoping across branches and modules.
  - **SHA-256** password hashing and Windows Registry session/configuration persistence.
  - Clear separation between quantitative stock movements (`InventoryTransactions`) and operational/security trails (`AuditLog`) injected inside transaction scopes.
  - Actor tracking (`ActorUserID`) across user creation, update, and deletion procedures (`SP_AddNewUser`, `SP_UpdateUser`, `SP_DeleteUser`) to record the actual executor.

---

## Tech Stack

| Layer / Area | Technology |
| :--- | :--- |
| **Language & Runtime** | C# / .NET Framework 4.8 |
| **Desktop UI** | Windows Forms, ReaLTaiizor, FontAwesome.Sharp 6.6 |
| **Data Access** | ADO.NET (Stored Procedures & Table-Valued Parameters) |
| **Database** | Microsoft SQL Server (19 Tables, 83 Stored Procedures) |
| **Architecture** | 3-Tier Architecture (PL / BLL / DAL) |

---

## Project Modules & Status

- [x] **Database Schema & Stored Procedures:** Complete 19-table schema and 83 transactional Stored Procedures with `AuditLog` integration on sensitive operations.
- [x] **Data Access Layer (DAL):** Full ADO.NET wrapper for all database operations, TVP bulk inserts, and `ActorUserID` propagation.
- [x] **Core Setup & RBAC (Module 1):** Branches, warehouses, users, roles/permissions, `clsPermissionGuard`, categories, products, suppliers, and customers.
- [x] **Purchasing Module:** Purchase orders/invoices, supplier tracking, automatic stock replenishment, and audit entries.
- [x] **Sales & Returns Module:** Customer invoicing, invoice cancellation, real-time stock validation, automated deduction/restoration, and standardized return reasons.
- [x] **Branch & Warehouse Transfers:** Inter-branch stock transfer requests, approval/execution workflows, and source-to-destination balance updates.
- [x] **Stock Adjustments:** Physical count reconciliation, increase/decrease adjustments, standardized reason dropdowns, and audit logging.
- [x] **Audit & Error Logging:** Dedicated `AuditLog` (with actor tracking), `ErrorLog`, and `InventoryTransactions` views/filters.

---

## Getting Started

### Prerequisites
- **Visual Studio 2022 / 2026** with the **.NET Desktop Development** workload (.NET Framework 4.8).
- **SQL Server 2019+** (Developer/Express Edition) and **SQL Server Management Studio (SSMS)**.

### Setup Instructions
1. **Clone the repository:**
   ```bash
   git clone https://github.com/amiralomar10-hue/Inventory.git
   ```
2. **Restore the database:**
   Execute the database schema and updated Stored Procedures scripts (including `AuditLog` and `ActorUserID` changes) inside SQL Server Management Studio (SSMS).
3. **Configure the connection string:**
   Update the `MyConnection` connection string in `App.config` (or the DAL configuration class) to match your local SQL Server instance.
4. **Build & Run:**
   Open the `.sln` solution file in Visual Studio, restore NuGet packages (`FontAwesome.Sharp`, `ReaLTaiizor`), rebuild the solution, and press `F5`.

---

## Screenshots & Demo

UI screenshots and a system walkthrough can be attached in a `docs/` or `screenshots/` folder for final presentation and release notes.

---

## Author

**Amir Alomar** — Informatics Engineering Student | .NET Backend Developer  
GitHub: [@amiralomar10-hue](https://github.com/amiralomar10-hue)  
LinkedIn: Amir Alomar
