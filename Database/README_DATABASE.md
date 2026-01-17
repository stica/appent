# Database Schema - Complete Project Documentation

Complete database schema for all modules in the project.

## 📊 Overview

**Total Tables:** 17
**Total Schemas:** 3

| Schema | Tables | Description |
|--------|--------|-------------|
| `Events` | 5 | Event management system |
| `SecurityManagement` | 6 | User authentication and authorization |
| `accounting` | 6 | Accounting and invoice management |

---

## 📁 SQL Scripts

### 1. **MASTER_Schema_Complete.sql**
Complete database schema for all modules.

**What it creates:**
- 3 database schemas
- 17 tables with all columns, constraints, and indexes
- Foreign key relationships

**Usage:**
```bash
sqlcmd -S localhost -d SnpDb -i MASTER_Schema_Complete.sql
```

---

### 2. **MASTER_SeedData_Complete.sql**
Seed data for all modules.

**What it inserts:**
- Test users
- Activities (Events module)
- User groups and policies (Security module)
- Chart of accounts - 40+ kontos (Accounting module)
- Sample suppliers (Accounting module)

**Usage:**
```bash
sqlcmd -S localhost -d SnpDb -i MASTER_SeedData_Complete.sql
```

---

### 3. **Accounting_Schema.sql** (Individual)
Accounting module schema only.

---

### 4. **Accounting_SeedData.sql** (Individual)
Accounting module seed data only.

---

## 📋 Complete Table List

### Events Module (`Events` schema)

#### 1. Activity
**Purpose:** Activity types for events

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| Name | NVARCHAR(255) | Activity name |
| Description | NVARCHAR(MAX) | Description |

**Indexes:**
- `IX_Activity_Name` on Name

---

#### 2. Event
**Purpose:** Events created by users

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| Name | NVARCHAR(255) | Event name |
| OwnerId | INT | User who created event |
| ActivityId | INT | FK to Activity |
| Address | NVARCHAR(500) | Event location |
| Time | DATETIME2 | Event time |
| CityId | INT | City reference |
| CountryId | INT | Country reference |
| IsOpenToEveryone | BIT | Public/Private |
| MinimumPersons | INT | Min attendees |
| MaximumPersons | INT | Max attendees |
| Description | NVARCHAR(MAX) | Event details |
| ImagePath | NVARCHAR(500) | Image URL |
| RepetitionType | INT | Recurring event type |
| AmIAttending | BIT | Computed field |

**Foreign Keys:**
- `ActivityId` → `Events.Activity.Id`

**Indexes:**
- `IX_Event_OwnerId`, `IX_Event_ActivityId`, `IX_Event_Time`, `IX_Event_CityId`

---

#### 3. EventAttendee
**Purpose:** Event attendance tracking

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| EventId | INT | FK to Event |
| UserId | INT | FK to User |

**Foreign Keys:**
- `EventId` → `Events.Event.Id` (CASCADE DELETE)

**Unique Constraint:** `(EventId, UserId)`

---

#### 4. EventRating
**Purpose:** User ratings for events

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| UserId | INT | User who rated |
| EventId | INT | FK to Event |
| Rating | DECIMAL(3,2) | Rating (0-5) |

**Foreign Keys:**
- `EventId` → `Events.Event.Id` (CASCADE DELETE)

**Unique Constraint:** `(UserId, EventId)`
**Check Constraint:** Rating between 0 and 5

---

#### 5. FollowedActivity
**Purpose:** User's followed activities

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| UserId | INT | FK to User |
| ActivityId | INT | FK to Activity |

**Foreign Keys:**
- `ActivityId` → `Events.Activity.Id`

**Unique Constraint:** `(UserId, ActivityId)`

---

### Security Module (`SecurityManagement` schema)

#### 6. User
**Purpose:** System users

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| FirstName | NVARCHAR(100) | First name |
| LastName | NVARCHAR(100) | Last name |
| UserName | NVARCHAR(100) | Username (unique) |
| Password | NVARCHAR(500) | Password hash |
| PhoneNumber | NVARCHAR(50) | Phone |
| IsConfirmed | BIT | Email confirmed |
| IsAdmin | BIT | Admin flag |
| ChangePasswordOnNextLogin | BIT | Force password change |
| CityId | INT | City reference |
| CountryId | INT | Country reference |
| DateCreated | DATETIME2 | Created timestamp |
| IsEnabled | BIT | Account enabled |

**Indexes:**
- `IX_User_UserName`, `IX_User_IsEnabled`, `IX_User_CityId`

**Unique Constraint:** Username

---

#### 7. LoginSession
**Purpose:** Active user sessions with JWT tokens

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| UserId | INT | FK to User |
| Created | DATETIME2 | Session created |
| Expires | DATETIME2 | Session expires |
| IpAddress | NVARCHAR(50) | Client IP |
| RefreshToken | NVARCHAR(500) | Refresh token |
| AccessToken | NVARCHAR(MAX) | JWT access token |

**Foreign Keys:**
- `UserId` → `SecurityManagement.User.Id` (CASCADE DELETE)

**Indexes:**
- `IX_LoginSession_UserId`, `IX_LoginSession_RefreshToken`, `IX_LoginSession_Expires`

---

#### 8. Policy
**Purpose:** Permission policies

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| Name | NVARCHAR(255) | Policy name (unique) |
| Document | NVARCHAR(MAX) | JSON policy document |

**Indexes:**
- `IX_Policy_Name`

**Unique Constraint:** Name

---

#### 9. UserGroup
**Purpose:** User groups/roles

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| Name | NVARCHAR(255) | Group name (unique) |

**Indexes:**
- `IX_UserGroup_Name`

**Unique Constraint:** Name

---

#### 10. UserGroupPolicy
**Purpose:** Policies assigned to groups

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| PolicyId | INT | FK to Policy |
| UserGroupId | INT | FK to UserGroup |

**Foreign Keys:**
- `PolicyId` → `SecurityManagement.Policy.Id` (CASCADE DELETE)
- `UserGroupId` → `SecurityManagement.UserGroup.Id` (CASCADE DELETE)

**Unique Constraint:** `(PolicyId, UserGroupId)`

---

#### 11. UserUserGroup
**Purpose:** Users assigned to groups

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| UserId | INT | FK to User |
| UserGroupId | INT | FK to UserGroup |

**Foreign Keys:**
- `UserId` → `SecurityManagement.User.Id` (CASCADE DELETE)
- `UserGroupId` → `SecurityManagement.UserGroup.Id` (CASCADE DELETE)

**Unique Constraint:** `(UserId, UserGroupId)`

---

### Accounting Module (`accounting` schema)

#### 12. User
**Purpose:** Accounting system users

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| Username | NVARCHAR(100) | Username (unique) |
| Email | NVARCHAR(255) | Email (unique) |
| PasswordHash | NVARCHAR(500) | BCrypt hash |
| CompanyName | NVARCHAR(255) | Company name |
| JibPib | NVARCHAR(50) | Tax ID |
| Role | INT | Role enum (1=Admin, 2=User, 3=Accountant) |
| CreatedAt | DATETIME2 | Created timestamp |
| UpdatedAt | DATETIME2 | Updated timestamp |

**Indexes:**
- `IX_User_Username`, `IX_User_Email`, `IX_User_JibPib`

**Unique Constraints:** Username, Email

---

#### 13. Supplier
**Purpose:** Supplier database

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| JibPib | NVARCHAR(50) | Tax ID (unique) |
| Name | NVARCHAR(255) | Supplier name |
| Address | NVARCHAR(500) | Address |
| City | NVARCHAR(100) | City |
| Country | NVARCHAR(100) | Country |
| CreatedAt | DATETIME2 | Created timestamp |
| UpdatedAt | DATETIME2 | Updated timestamp |

**Indexes:**
- `IX_Supplier_JibPib`, `IX_Supplier_Name`

**Unique Constraint:** JibPib

---

#### 14. Konto
**Purpose:** Chart of accounts

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| Code | NVARCHAR(20) | Account code (unique) |
| Name | NVARCHAR(255) | Account name |
| Category | NVARCHAR(100) | Category |
| IsFrequentlyUsed | BIT | Frequently used flag |
| UsageCount | INT | Usage counter |
| CreatedAt | DATETIME2 | Created timestamp |
| UpdatedAt | DATETIME2 | Updated timestamp |

**Indexes:**
- `IX_Konto_Code`, `IX_Konto_Category`, `IX_Konto_UsageCount` (DESC)

**Unique Constraint:** Code

---

#### 15. Invoice
**Purpose:** Invoices

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| UserId | INT | FK to User |
| UploadId | NVARCHAR(100) | OCR upload ID |
| SupplierId | INT | FK to Supplier (optional) |
| SupplierJibPib | NVARCHAR(50) | Supplier tax ID |
| SupplierName | NVARCHAR(255) | Supplier name |
| SupplierAddress | NVARCHAR(500) | Supplier address |
| SupplierCity | NVARCHAR(100) | Supplier city |
| SupplierCountry | NVARCHAR(100) | Supplier country |
| CustomerJibPib | NVARCHAR(50) | Customer tax ID |
| CustomerName | NVARCHAR(255) | Customer name |
| CustomerAddress | NVARCHAR(500) | Customer address |
| CustomerCity | NVARCHAR(100) | Customer city |
| CustomerCountry | NVARCHAR(100) | Customer country |
| IssueDate | DATETIME2 | Invoice issue date |
| BookingDate | DATETIME2 | Booking date |
| DueDate | DATETIME2 | Due date |
| Subtotal | DECIMAL(18,2) | Subtotal amount |
| VatTotal | DECIMAL(18,2) | Total VAT |
| Total | DECIMAL(18,2) | Total amount |
| Status | INT | Status enum (1=Draft, 2=Pending, 3=Approved, 4=Rejected, 5=Booked) |
| CreatedAt | DATETIME2 | Created timestamp |
| UpdatedAt | DATETIME2 | Updated timestamp |

**Foreign Keys:**
- `UserId` → `accounting.User.Id`
- `SupplierId` → `accounting.Supplier.Id`

**Indexes:**
- `IX_Invoice_UserId`, `IX_Invoice_Status`, `IX_Invoice_IssueDate` (DESC), `IX_Invoice_SupplierJibPib`

---

#### 16. LineItem
**Purpose:** Invoice line items

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| InvoiceId | INT | FK to Invoice |
| KontoId | INT | FK to Konto (optional) |
| KontoCode | NVARCHAR(20) | Konto code |
| KontoName | NVARCHAR(255) | Konto name |
| Description | NVARCHAR(500) | Item description |
| Amount | DECIMAL(18,2) | Amount |
| Vat | DECIMAL(5,2) | VAT percentage |
| VatAmount | DECIMAL(18,2) | VAT amount |
| Total | DECIMAL(18,2) | Total |
| CreatedAt | DATETIME2 | Created timestamp |
| UpdatedAt | DATETIME2 | Updated timestamp |

**Foreign Keys:**
- `InvoiceId` → `accounting.Invoice.Id` (CASCADE DELETE)
- `KontoId` → `accounting.Konto.Id`

**Indexes:**
- `IX_LineItem_InvoiceId`, `IX_LineItem_KontoId`

---

#### 17. KufEntry
**Purpose:** KUF system entries

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key |
| InvoiceId | INT | FK to Invoice |
| UserId | INT | FK to User |
| EntryDate | DATETIME2 | Entry date |
| Status | INT | Status enum (1=Pending, 2=Submitted, 3=Approved, 4=Rejected) |
| Notes | NVARCHAR(MAX) | Notes |
| CreatedAt | DATETIME2 | Created timestamp |
| UpdatedAt | DATETIME2 | Updated timestamp |

**Foreign Keys:**
- `InvoiceId` → `accounting.Invoice.Id`
- `UserId` → `accounting.User.Id`

**Indexes:**
- `IX_KufEntry_InvoiceId`, `IX_KufEntry_Status`, `IX_KufEntry_EntryDate` (DESC)

---

## 🔗 Relationships

### Events Module
```
Activity
  ↓ (1:N)
Event
  ↓ (1:N)
EventAttendee, EventRating

Activity
  ↓ (1:N)
FollowedActivity
```

### Security Module
```
User
  ↓ (1:N)
LoginSession, UserUserGroup

UserGroup
  ↓ (1:N)
UserGroupPolicy, UserUserGroup

Policy
  ↓ (1:N)
UserGroupPolicy
```

### Accounting Module
```
User
  ↓ (1:N)
Invoice, KufEntry

Supplier
  ↓ (1:N)
Invoice

Invoice
  ↓ (1:N)
LineItem, KufEntry

Konto
  ↓ (1:N)
LineItem
```

---

## 🚀 Quick Start

### 1. Create Database (if not exists)
```sql
CREATE DATABASE SnpDb
GO
USE SnpDb
GO
```

### 2. Run Schema Script
```bash
sqlcmd -S localhost -d SnpDb -i MASTER_Schema_Complete.sql
```

### 3. Run Seed Data Script
```bash
sqlcmd -S localhost -d SnpDb -i MASTER_SeedData_Complete.sql
```

### 4. Verify
```sql
-- Check tables
SELECT
    s.name AS SchemaName,
    t.name AS TableName,
    COUNT(c.column_id) AS ColumnCount
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
LEFT JOIN sys.columns c ON t.object_id = c.object_id
WHERE s.name IN ('Events', 'SecurityManagement', 'accounting')
GROUP BY s.name, t.name
ORDER BY s.name, t.name

-- Check row counts
SELECT 'Events.Activity' AS [Table], COUNT(*) AS [Rows] FROM [Events].[Activity]
UNION ALL SELECT 'Security.User', COUNT(*) FROM [SecurityManagement].[User]
UNION ALL SELECT 'Accounting.Konto', COUNT(*) FROM [accounting].[Konto]
```

---

## 📊 Test Data

### Security Module Users
```
Username: admin
Password: admin123
Role: Admin

Username: testuser
Password: password123
Role: Regular User
```

### Accounting Module Users
```
Username: admin
Password: admin123
Role: Admin
```

### Events Module
- 10 sample activities (Football, Basketball, Tennis, etc.)

### Accounting Module
- 40+ chart of accounts (Konto)
- 6 sample suppliers

---

## 🔧 Maintenance Scripts

### Reset All Data (CAUTION!)
```sql
-- Delete all data but keep schema
DELETE FROM [Events].[EventRating]
DELETE FROM [Events].[EventAttendee]
DELETE FROM [Events].[FollowedActivity]
DELETE FROM [Events].[Event]
DELETE FROM [Events].[Activity]

DELETE FROM [SecurityManagement].[LoginSession]
DELETE FROM [SecurityManagement].[UserUserGroup]
DELETE FROM [SecurityManagement].[UserGroupPolicy]
DELETE FROM [SecurityManagement].[UserGroup]
DELETE FROM [SecurityManagement].[Policy]
DELETE FROM [SecurityManagement].[User]

DELETE FROM [accounting].[KufEntry]
DELETE FROM [accounting].[LineItem]
DELETE FROM [accounting].[Invoice]
DELETE FROM [accounting].[Konto]
DELETE FROM [accounting].[Supplier]
DELETE FROM [accounting].[User]

-- Then run seed data script again
```

### Drop All Tables (CAUTION!)
```sql
-- Drop in reverse dependency order
DROP TABLE IF EXISTS [Events].[EventRating]
DROP TABLE IF EXISTS [Events].[EventAttendee]
DROP TABLE IF EXISTS [Events].[FollowedActivity]
DROP TABLE IF EXISTS [Events].[Event]
DROP TABLE IF EXISTS [Events].[Activity]

DROP TABLE IF EXISTS [SecurityManagement].[LoginSession]
DROP TABLE IF EXISTS [SecurityManagement].[UserUserGroup]
DROP TABLE IF EXISTS [SecurityManagement].[UserGroupPolicy]
DROP TABLE IF EXISTS [SecurityManagement].[UserGroup]
DROP TABLE IF EXISTS [SecurityManagement].[Policy]
DROP TABLE IF EXISTS [SecurityManagement].[User]

DROP TABLE IF EXISTS [accounting].[KufEntry]
DROP TABLE IF EXISTS [accounting].[LineItem]
DROP TABLE IF EXISTS [accounting].[Invoice]
DROP TABLE IF EXISTS [accounting].[Konto]
DROP TABLE IF EXISTS [accounting].[Supplier]
DROP TABLE IF EXISTS [accounting].[User]

-- Then run schema script again
```

---

## 📚 Additional Resources

- [MASTER_Schema_Complete.sql](MASTER_Schema_Complete.sql) - Full schema script
- [MASTER_SeedData_Complete.sql](MASTER_SeedData_Complete.sql) - Full seed data script
- [Accounting_Schema.sql](Accounting_Schema.sql) - Accounting module only
- [Accounting_SeedData.sql](Accounting_SeedData.sql) - Accounting seed data only

---

## ✅ Schema Status

**Last Updated:** 2025-01-17
**Version:** 1.0
**Total Tables:** 17
**Total Schemas:** 3

