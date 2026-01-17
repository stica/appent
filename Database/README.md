# Database Scripts

Complete database schema and seed data scripts for the entire project.

## 🚀 Quick Start

### Run Both Scripts (Recommended)

```bash
# 1. Create all tables and schemas
sqlcmd -S localhost -d SnpDb -i MASTER_Schema_Complete.sql

# 2. Insert seed data
sqlcmd -S localhost -d SnpDb -i MASTER_SeedData_Complete.sql
```

**Done!** Your database is now ready with:
- 17 tables across 3 schemas
- Test users (admin/admin123)
- 40+ chart of accounts
- Sample data for testing

---

## 📁 Files

| File | Purpose |
|------|---------|
| **MASTER_Schema_Complete.sql** | ✅ **USE THIS** - All modules schema |
| **MASTER_SeedData_Complete.sql** | ✅ **USE THIS** - All modules test data |
| **Accounting_Schema.sql** | Individual: Accounting schema only |
| **Accounting_SeedData.sql** | Individual: Accounting seed data only |
| **README_DATABASE.md** | 📚 Complete documentation |
| **DATABASE_COMPLETE_SUMMARY.md** | 📊 Summary & statistics |

---

## 📊 What Gets Created

**Schemas:** 3
- Events
- SecurityManagement
- accounting

**Tables:** 17
- Events Module: 5 tables
- Security Module: 6 tables
- Accounting Module: 6 tables

**Test Data:**
- Users, groups, policies
- 10 activities
- 40+ chart of accounts
- 6 sample suppliers

---

## 🧪 Test Credentials

**Login credentials after running seed data:**

```
Username: admin
Password: admin123
```

---

## 📚 Documentation

For detailed information, see:
- **[DATABASE_COMPLETE_SUMMARY.md](DATABASE_COMPLETE_SUMMARY.md)** - Quick overview
- **[README_DATABASE.md](README_DATABASE.md)** - Full documentation

---

## ✅ Verification

After running scripts, verify with:

```sql
-- Check tables
SELECT s.name + '.' + t.name AS TableName
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE s.name IN ('Events', 'SecurityManagement', 'accounting')
ORDER BY s.name, t.name

-- Check data
SELECT 'Kontos' AS Data, COUNT(*) AS Count FROM [accounting].[Konto]
UNION ALL SELECT 'Suppliers', COUNT(*) FROM [accounting].[Supplier]
UNION ALL SELECT 'Users (Security)', COUNT(*) FROM [SecurityManagement].[User]
UNION ALL SELECT 'Users (Accounting)', COUNT(*) FROM [accounting].[User]
```

Expected output:
- Tables: 17
- Kontos: 40+
- Suppliers: 6
- Users: 2-3

---

**Ready to use!** 🎉