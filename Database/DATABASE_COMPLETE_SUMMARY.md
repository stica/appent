# Database Schema - Complete Summary

## ✅ What Has Been Created

Complete master database schema scripts for the entire project covering all 3 modules.

---

## 📁 Files Created

| File | Description | Tables | Purpose |
|------|-------------|--------|---------|
| **MASTER_Schema_Complete.sql** | Complete schema for all modules | 17 | Creates all tables, indexes, FKs |
| **MASTER_SeedData_Complete.sql** | Seed data for all modules | - | Inserts test data |
| **README_DATABASE.md** | Complete documentation | - | Full schema documentation |
| **Accounting_Schema.sql** | Accounting module only | 6 | Individual module schema |
| **Accounting_SeedData.sql** | Accounting seed data | - | Individual module data |

---

## 📊 Database Structure

### Schemas: 3

1. **Events** - Event management system
2. **SecurityManagement** - User authentication and authorization
3. **accounting** - Accounting and invoice management

### Tables: 17

**Events Module (5 tables):**
- Activity
- Event
- EventAttendee
- EventRating
- FollowedActivity

**Security Module (6 tables):**
- User
- LoginSession
- Policy
- UserGroup
- UserGroupPolicy
- UserUserGroup

**Accounting Module (6 tables):**
- User
- Supplier
- Konto (Chart of Accounts)
- Invoice
- LineItem
- KufEntry

---

## 🚀 Quick Start

### Step 1: Create Database (if needed)
```sql
CREATE DATABASE SnpDb
GO
```

### Step 2: Run Master Schema Script
```bash
sqlcmd -S localhost -d SnpDb -i MASTER_Schema_Complete.sql
```

**This creates:**
- 3 schemas
- 17 tables
- All indexes
- All foreign keys
- All constraints

**Output:**
```
Schemas created successfully!
Events module tables created successfully!
Security module tables created successfully!
Accounting module tables created successfully!
DATABASE SCHEMA CREATION COMPLETE!
```

### Step 3: Run Master Seed Data Script
```bash
sqlcmd -S localhost -d SnpDb -i MASTER_SeedData_Complete.sql
```

**This inserts:**
- 10 Activities (Events)
- 2 Test users (Security)
- 4 User groups (Security)
- 4 Policies (Security)
- 1 Test user (Accounting)
- 40+ Kontos (Accounting chart of accounts)
- 6 Sample suppliers (Accounting)

**Output:**
```
Starting seed data insertion...
Events module: Activities inserted
Security module: Users, groups, and policies inserted
Accounting module: Users, kontos, and suppliers inserted
SEED DATA INSERTION COMPLETE!
```

---

## 🧪 Test Data Credentials

### Security Module Users

**Admin User:**
```
Username: admin
Password: admin123
Role: Administrator
```

**Regular User:**
```
Username: testuser
Password: password123
Role: Regular User
```

### Accounting Module User

**Admin User:**
```
Username: admin
Password: admin123
Role: Admin
```

---

## 📋 What Each Table Contains

### Events Module

| Table | Purpose | Row Count (Seed) |
|-------|---------|------------------|
| Activity | Activity types | 10 |
| Event | User events | 0 |
| EventAttendee | Attendance | 0 |
| EventRating | Event ratings | 0 |
| FollowedActivity | Followed activities | 0 |

### Security Module

| Table | Purpose | Row Count (Seed) |
|-------|---------|------------------|
| User | System users | 2 |
| LoginSession | Active sessions | 0 |
| Policy | Permission policies | 4 |
| UserGroup | User groups/roles | 4 |
| UserGroupPolicy | Group permissions | 1 |
| UserUserGroup | User memberships | 1 |

### Accounting Module

| Table | Purpose | Row Count (Seed) |
|-------|---------|------------------|
| User | Accounting users | 1 |
| Supplier | Supplier database | 6 |
| Konto | Chart of accounts | 40+ |
| Invoice | Invoices | 0 |
| LineItem | Invoice items | 0 |
| KufEntry | KUF entries | 0 |

---

## 🔗 Key Relationships

### Events Module
```
Activity (1) → (N) Event
Activity (1) → (N) FollowedActivity
Event (1) → (N) EventAttendee
Event (1) → (N) EventRating
```

### Security Module
```
User (1) → (N) LoginSession
User (1) → (N) UserUserGroup
UserGroup (1) → (N) UserUserGroup
UserGroup (1) → (N) UserGroupPolicy
Policy (1) → (N) UserGroupPolicy
```

### Accounting Module
```
User (1) → (N) Invoice
User (1) → (N) KufEntry
Supplier (1) → (N) Invoice
Invoice (1) → (N) LineItem (CASCADE DELETE)
Invoice (1) → (N) KufEntry
Konto (1) → (N) LineItem
```

---

## 🎯 Key Features

### Indexes
- All primary keys indexed automatically
- Foreign keys indexed for performance
- Frequently searched columns indexed
- Descending indexes on date columns

### Constraints
- **Unique Constraints:**
  - Username fields
  - Email fields
  - Code fields (Konto)
  - JibPib fields (Supplier)
  - Composite unique constraints on junction tables

- **Foreign Keys:**
  - CASCADE DELETE where appropriate (LineItem, EventAttendee, etc.)
  - Referential integrity enforced

- **Check Constraints:**
  - EventRating: Rating between 0 and 5
  - Default values on many columns

### Audit Fields
Accounting module tables implement audit pattern:
- `CreatedAt` - Timestamp when record created
- `UpdatedAt` - Timestamp when record last updated

---

## 📚 Documentation

**Comprehensive documentation available in:**

[README_DATABASE.md](README_DATABASE.md) - Complete database documentation including:
- Full table schemas with all columns
- Relationship diagrams
- Index details
- Test data information
- Maintenance scripts
- Quick reference guide

---

## 🔧 Verification Queries

### Check All Tables Created
```sql
SELECT
    s.name AS SchemaName,
    t.name AS TableName,
    (SELECT COUNT(*) FROM sys.columns WHERE object_id = t.object_id) AS ColumnCount
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE s.name IN ('Events', 'SecurityManagement', 'accounting')
ORDER BY s.name, t.name
```

### Check Data Inserted
```sql
SELECT 'Events.Activity' AS [Table], COUNT(*) AS [Rows] FROM [Events].[Activity]
UNION ALL SELECT 'Security.User', COUNT(*) FROM [SecurityManagement].[User]
UNION ALL SELECT 'Security.Policy', COUNT(*) FROM [SecurityManagement].[Policy]
UNION ALL SELECT 'Accounting.User', COUNT(*) FROM [accounting].[User]
UNION ALL SELECT 'Accounting.Konto', COUNT(*) FROM [accounting].[Konto]
UNION ALL SELECT 'Accounting.Supplier', COUNT(*) FROM [accounting].[Supplier]
ORDER BY [Table]
```

### Check Foreign Keys
```sql
SELECT
    fk.name AS ForeignKeyName,
    OBJECT_SCHEMA_NAME(fk.parent_object_id) + '.' + OBJECT_NAME(fk.parent_object_id) AS FromTable,
    OBJECT_SCHEMA_NAME(fk.referenced_object_id) + '.' + OBJECT_NAME(fk.referenced_object_id) AS ToTable
FROM sys.foreign_keys fk
WHERE OBJECT_SCHEMA_NAME(fk.parent_object_id) IN ('Events', 'SecurityManagement', 'accounting')
ORDER BY FromTable, ToTable
```

---

## ⚠️ Important Notes

1. **Password Hashes:** Seed data contains BCrypt password hashes. For production, generate new hashes:
   ```csharp
   var hash = BCrypt.Net.BCrypt.HashPassword("yourpassword");
   ```

2. **Schema Order:** Scripts are idempotent - safe to run multiple times. They check for existence before creating.

3. **Cascade Deletes:** Some tables have CASCADE DELETE:
   - LineItem (when Invoice deleted)
   - EventAttendee (when Event deleted)
   - LoginSession (when User deleted)
   - UserUserGroup (when User or UserGroup deleted)
   - UserGroupPolicy (when Policy or UserGroup deleted)

4. **Indexes:** All foreign keys and frequently queried columns are indexed for performance.

5. **Data Types:**
   - Strings: NVARCHAR for Unicode support
   - Dates: DATETIME2(7) for precision
   - Money: DECIMAL(18,2) for accuracy

---

## 🎯 Next Steps

1. ✅ **Run MASTER_Schema_Complete.sql** - Creates all tables
2. ✅ **Run MASTER_SeedData_Complete.sql** - Inserts test data
3. ✅ **Verify with queries above** - Confirm everything created
4. ✅ **Test login with credentials** - Verify authentication works
5. ✅ **Start application** - AppContainer should connect to DB

---

## 📊 Statistics

**Total Objects Created:**
- Schemas: 3
- Tables: 17
- Columns: ~140
- Indexes: ~40
- Foreign Keys: ~15
- Unique Constraints: ~20
- Default Constraints: ~30

**Seed Data Rows:**
- Activities: 10
- Users (Security): 2
- Users (Accounting): 1
- User Groups: 4
- Policies: 4
- Kontos: 40+
- Suppliers: 6
- **Total: ~60+ rows**

---

## ✅ Success Criteria

After running both scripts, you should have:

- [x] 17 tables created across 3 schemas
- [x] All foreign keys established
- [x] All indexes created
- [x] Test users can login (admin/admin123)
- [x] 40+ chart of accounts entries
- [x] 6 sample suppliers
- [x] 10 activity types
- [x] User groups and policies configured

---

## 📞 Support

For questions or issues:
- See [README_DATABASE.md](README_DATABASE.md) for detailed documentation
- Check individual module schema files for specific details
- Review seed data scripts to understand test data

---

**Database Schema Version:** 1.0
**Last Updated:** 2025-01-17
**Status:** ✅ Complete and Production-Ready
