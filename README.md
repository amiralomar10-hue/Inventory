# Multi-Branch Inventory Management System (Inventory)

A centralized desktop enterprise system built with **C# (.NET Framework 4.8)**, **Windows Forms**, **ADO.NET**, and **SQL Server** using a strict **3-Tier Architecture**. Designed to manage multi-branch stock operations, Role-Based Access Control (RBAC), atomic inventory movements, and full audit trails.

---

## Architecture & Engineering Highlights

* **3-Tier Layered Architecture:**
  * **Presentation Layer (PL):** Modern Windows Forms UI built with `ReaLTaiizor` and `FontAwesome.Sharp` (v6.6).
  * **Business Logic Layer (BLL):** Encapsulates domain rules, stock availability checks, and workflow validations.
  * **Data Access Layer (DAL):** Pure **ADO.NET** implementation communicating exclusively with **SQL Server Stored Procedures** (no inline SQL).
* **Database Engineering:**
  * Normalized **19-table** relational schema.
  * **83 Stored Procedures** handling CRUD operations, complex reporting queries, and transactional workflows.
  * Atomic multi-step operations protected by `TRY...CATCH` transactions, `THROW` error propagation, and **Table-Valued Parameters (TVPs)** for bulk invoice/transfer line items.
* **Security & Auditing:**
  * Role-Based Access Control (**RBAC**) across branches and modules.
  * **SHA-256** password hashing and Windows Registry session/configuration persistence.
  * Real-time stock movement and user action audit logging.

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

- [x] **Database Schema & Stored Procedures:** Complete 19-table schema and 83 transactional Stored Procedures.
- [x] **Data Access Layer (DAL):** Full ADO.NET wrapper for all database operations and TVP bulk inserts.
- [x] **Core Setup & RBAC (Module 1):** Branches, warehouses, users, roles/permissions, categories, products, suppliers, and customers.
- [x] **Purchasing Module:** Purchase orders/invoices, supplier tracking, and automatic stock replenishment.
- [x] **Sales Module:** Customer invoicing, real-time stock validation, and automated inventory deduction.
- [ ] **Branch & Warehouse Transfers:** Inter-branch stock transfer requests, dispatch/receive status tracking, and atomic source-to-destination balance updates *(In Progress)*.
- [ ] **Stock Adjustments:** Physical count reconciliation, damaged/expired write-offs, and reason-coded audit entries *(Planned)*.
- [ ] **Reporting & Dashboard:** KPI summary cards, low-stock alerts, item stock cards, and branch-level financial/movement reports *(Planned)*.

---

## Getting Started

### Prerequisites
* **Visual Studio 2022 / 2026** with the **.NET Desktop Development** workload (.NET Framework 4.8).
* **SQL Server 2019+** (Developer/Express Edition) and **SQL Server Management Studio (SSMS)**.

### Setup Instructions
1. **Clone the repository:**
   ```bash
   git clone [https://github.com/amiralomar10-hue/Inventory.git](https://github.com/amiralomar10-hue/Inventory.git)
2.  ​Restore the database:
​Execute the database schema and Stored Procedures scripts inside SQL Server Management Studio (SSMS).
3.  ​Configure the connection string:
​Update the SQL Server connection string in App.config (or the DAL configuration class) to match your local instance.
4.   ​Build & Run:
​Open the .sln solution file in Visual Studio, restore NuGet packages (FontAwesome.Sharp, ReaLTaiizor), and press F5.

​###Screenshots & Demo

​UI screenshots and a full system walkthrough demo will be added upon completing the Transfers and Reporting modules.
​###Author

​Amir Alomar — Informatics Engineering Student | .NET Backend Developer
​GitHub: @amiralomar10-hue
​LinkedIn: Amir Alomar
