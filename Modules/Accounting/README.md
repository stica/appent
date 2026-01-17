# Accounting Module - ASP.NET Core API

Kompletna backend aplikacija za mobilnu/web accounting aplikaciju sa GraphQL API-jem.

## Arhitektura

Modul je implementiran prema vašoj postojećoj arhitekturi:
- **Modularni Monolit** sa Clean Architecture principima
- **CQRS Pattern** (Commands/Views/Entities)
- **Manager Pattern** za business logiku
- **Dapper** za data access
- **GraphQL** (HotChocolate) za API
- **Redis** za caching
- **JWT** za autentifikaciju
- **AutoMapper** za mappings

## Struktura Projekta

```
Accounting/
├── Accounting.Domain/              # Domain Layer
│   ├── Contract/
│   │   ├── Entities/              # Database entities
│   │   │   ├── User.cs
│   │   │   ├── Invoice.cs
│   │   │   ├── LineItem.cs
│   │   │   ├── Konto.cs
│   │   │   ├── KufEntry.cs
│   │   │   └── Supplier.cs
│   │   ├── Commands/              # CQRS Write models
│   │   │   ├── RegisterUserCommand.cs
│   │   │   ├── CreateInvoiceCommand.cs
│   │   │   ├── UpdateInvoiceCommand.cs
│   │   │   ├── CreateKufEntryCommand.cs
│   │   │   └── CreateSupplierCommand.cs
│   │   ├── Views/                 # CQRS Read models
│   │   │   ├── UserView.cs
│   │   │   ├── InvoiceView.cs
│   │   │   ├── KontoView.cs
│   │   │   ├── KufEntryView.cs
│   │   │   └── SupplierView.cs
│   │   └── Enums/
│   │       ├── InvoiceStatus.cs
│   │       ├── UserRole.cs
│   │       └── KufEntryStatus.cs
│   └── Managers/                  # Business Logic
│       ├── Auth/
│       │   ├── IAuthManager.cs
│       │   └── AuthManager.cs
│       ├── Invoice/
│       │   ├── IInvoiceManager.cs
│       │   └── InvoiceManager.cs
│       ├── Konto/
│       ├── Kuf/
│       └── Supplier/
│
└── Accounting.Api/                 # API Layer
    ├── Contract/
    │   ├── Dtos/                  # Data Transfer Objects
    │   ├── Requests/              # Request models
    │   └── Responses/             # Response models
    ├── GraphQL/
    │   ├── Queries/               # GraphQL queries
    │   │   └── AccountingQueries.cs
    │   └── Mutations/             # GraphQL mutations
    │       └── AccountingMutations.cs
    ├── Services/
    │   ├── IJwtService.cs
    │   └── JwtService.cs
    └── Bootstraper.cs             # AutoMapper configuration
```

## Database Schema

Accounting modul koristi `accounting` schema sa sledećim tabelama:

- **User** - Korisnici sistema
- **Supplier** - Dobavljači
- **Konto** - Kontni plan
- **Invoice** - Fakture
- **LineItem** - Stavke faktura
- **KufEntry** - KUF unosi

## Setup & Installation

### 1. Database Setup

Izvršite SQL skripte redom:

```bash
# 1. Kreirajte schema i tabele
sqlcmd -S localhost -d YourDatabase -i Database/Accounting_Schema.sql

# 2. Ubacite seed podatke (test user, kontos, suppliers)
sqlcmd -S localhost -d YourDatabase -i Database/Accounting_SeedData.sql
```

### 2. AppSettings Configuration

Dodajte u `appSettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=YourDatabase;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "your-secret-key-must-be-at-least-32-characters-long!",
    "ExpiresInMinutes": 60,
    "Issuer": "AccountingApp",
    "Audience": "AccountingAppUsers"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:8100",
      "capacitor://localhost",
      "ionic://localhost"
    ]
  }
}
```

### 3. Register Module in Startup.cs

Dodajte u `AppContainer/Startup.cs`:

```csharp
using Accounting.Api;
using Accounting.Api.GraphQL.Queries;
using Accounting.Api.GraphQL.Mutations;
using Accounting.Api.Services;
using Accounting.Domain.Managers.Auth;
using Accounting.Domain.Managers.Invoice;
using Accounting.Domain.Managers.Konto;
using Accounting.Domain.Managers.Kuf;
using Accounting.Domain.Managers.Supplier;

public void ConfigureServices(IServiceCollection services)
{
    // ... existing services ...

    // Accounting Module - Managers
    services.AddSingleton<IAuthManager, AuthManager>();
    services.AddSingleton<IInvoiceManager, InvoiceManager>();
    services.AddSingleton<IKontoManager, KontoManager>();
    services.AddSingleton<IKufManager, KufManager>();
    services.AddSingleton<ISupplierManager, SupplierManager>();

    // Accounting Module - Services
    services.AddSingleton<IJwtService, JwtService>();

    // AutoMapper - Accounting Profile
    services.AddAutoMapper(typeof(Accounting.Api.Bootstraper));

    // GraphQL - Add Accounting Queries and Mutations
    services.AddGraphQLServer()
        .AddQueryType<AccountingQueries>()
        .AddMutationType<AccountingMutations>()
        .AddAuthorization();

    // JWT Authentication
    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = Configuration["JwtSettings:Issuer"],
                ValidAudience = Configuration["JwtSettings:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(Configuration["JwtSettings:Secret"])
                )
            };
        });

    // CORS
    services.AddCors(options =>
    {
        options.AddDefaultPolicy(builder =>
        {
            builder.WithOrigins(Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>())
                   .AllowAnyMethod()
                   .AllowAnyHeader()
                   .AllowCredentials();
        });
    });
}

public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
{
    // ... existing middleware ...

    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    // ... rest of pipeline ...
}
```

### 4. Build Projects

```bash
dotnet build Modules/Accounting/Accounting.Domain/Accounting.Domain.csproj
dotnet build Modules/Accounting/Accounting.Api/Accounting.Api.csproj
dotnet build AppContainer/AppContainer.csproj
```

## GraphQL API Endpoints

GraphQL endpoint: `http://localhost:5000/graphql`

### Authentication

**Register:**
```graphql
mutation {
  register(request: {
    username: "testuser"
    email: "[email protected]"
    password: "password123"
    companyName: "My Company d.o.o."
    jibPib: "123456789"
  }) {
    token
    expiresIn
    user {
      id
      username
      email
      companyName
      role
    }
  }
}
```

**Login:**
```graphql
mutation {
  login(request: {
    username: "admin"
    password: "admin123"
  }) {
    token
    expiresIn
    user {
      id
      username
      email
      role
    }
  }
}
```

### Invoices

**Get All Invoices (Paginated):**
```graphql
query {
  getInvoices(userId: 1, page: 0, size: 20, status: "Draft") {
    items {
      id
      supplier {
        name
        jibPib
      }
      customer {
        name
        jibPib
      }
      totals {
        subtotal
        vatTotal
        total
      }
      status
      createdAt
    }
    total
    page
    size
  }
}
```

**Get Invoice by ID:**
```graphql
query {
  getInvoice(id: 1) {
    id
    supplier { name jibPib }
    customer { name jibPib }
    dates {
      issueDate
      bookingDate
      dueDate
    }
    lineItems {
      konto { code name }
      description
      amount
      vat
      total
    }
    totals {
      subtotal
      vatTotal
      total
    }
    status
  }
}
```

**Create Invoice:**
```graphql
mutation {
  createInvoice(
    userId: 1
    request: {
      supplier: {
        jibPib: "111222333"
        name: "Elektro Distribucija"
        address: "Bulevar 10"
        city: "Sarajevo"
        country: "BiH"
      }
      customer: {
        jibPib: "123456789"
        name: "My Company"
        address: "Street 1"
        city: "Sarajevo"
        country: "BiH"
      }
      dates: {
        issueDate: "2025-01-05"
        bookingDate: "2025-01-05"
      }
      lineItems: [
        {
          kontoCode: "5110"
          description: "Električna energija"
          amount: 100.00
          vat: 17.00
          vatAmount: 17.00
          total: 117.00
        }
      ]
      totals: {
        subtotal: 100.00
        vatTotal: 17.00
        total: 117.00
      }
      status: "Draft"
    }
  )
}
```

**Upload Invoice Image:**
```graphql
mutation {
  uploadInvoiceImage(
    userId: 1
    request: { image: "base64_encoded_image_string" }
  ) {
    uploadId
    message
  }
}
```

**Parse Uploaded Invoice (OCR):**
```graphql
query {
  parseUploadedInvoice(uploadId: "upload-id-here") {
    supplier { name jibPib }
    dates { issueDate bookingDate }
    totals { subtotal vatTotal total }
  }
}
```

### Kontos (Chart of Accounts)

**Get All Kontos:**
```graphql
query {
  getKontos {
    id
    code
    name
    category
    isFrequentlyUsed
    usageCount
  }
}
```

**Search Kontos:**
```graphql
query {
  searchKontos(query: "5110") {
    code
    name
    category
  }
}
```

**Get Most Used Kontos:**
```graphql
query {
  getMostUsedKontos(limit: 10) {
    code
    name
    usageCount
  }
}
```

### KUF Entries

**Create KUF Entry:**
```graphql
mutation {
  createKufEntry(
    userId: 1
    request: {
      invoiceId: 1
      entryDate: "2025-01-05"
      notes: "Submitted to KUF system"
    }
  )
}
```

**Get KUF Entries by Invoice:**
```graphql
query {
  getKufEntriesByInvoice(invoiceId: 1) {
    id
    entryDate
    status
    notes
    createdAt
  }
}
```

### Suppliers

**Get Supplier by JIB:**
```graphql
query {
  getSupplierByJib(jibPib: "111222333") {
    id
    jibPib
    name
    address
    city
    country
  }
}
```

**Get All Suppliers:**
```graphql
query {
  getSuppliers {
    jibPib
    name
    city
  }
}
```

## Test User

Default test user:
- **Username:** `admin`
- **Password:** `admin123`
- **Role:** Admin

## Enums

### InvoiceStatus
- `Draft` = 1
- `Pending` = 2
- `Approved` = 3
- `Rejected` = 4
- `Booked` = 5

### UserRole
- `Admin` = 1
- `User` = 2
- `Accountant` = 3

### KufEntryStatus
- `Pending` = 1
- `Submitted` = 2
- `Approved` = 3
- `Rejected` = 4

## Features Implemented

✅ **Authentication & Authorization**
- JWT token generation
- BCrypt password hashing
- Role-based access control
- User registration and login

✅ **Invoice Management**
- CRUD operations for invoices
- Line items with konto mapping
- Supplier and customer information
- Invoice dates (issue, booking, due)
- Automatic totals calculation
- Invoice status workflow
- Pagination support

✅ **OCR Upload Support**
- Image upload endpoint
- Parse uploaded invoice (placeholder for OCR integration)
- Upload ID tracking

✅ **Konto (Chart of Accounts)**
- Complete Serbian/Bosnian accounting plan
- Search functionality
- Most used kontos tracking
- Usage count statistics

✅ **KUF Integration**
- KUF entry creation
- Status tracking
- Mock submission (ready for real KUF API integration)

✅ **Supplier Management**
- Supplier lookup by JIB/PIB
- Supplier creation
- Supplier database

## TODO / Future Enhancements

- [ ] **OCR Integration:** Implementirati Tesseract.NET ili Azure Computer Vision za OCR parsing
- [ ] **Real KUF API:** Zamijeniti mock KUF submission sa stvarnim API-jem
- [ ] **File Storage:** Dodati Azure Blob Storage ili AWS S3 za čuvanje slika faktura
- [ ] **Redis Caching:** Dodati caching servise za Kontos i Suppliers
- [ ] **Validation:** FluentValidation za request validaciju
- [ ] **Email Notifications:** Notifikacije za nove fakture, KUF status
- [ ] **Reports:** Izvještaji (mjesečni, godišnji, po dobavljačima)
- [ ] **Multi-tenancy:** Podrška za više kompanija
- [ ] **Audit Log:** Tracking svih izmjena

## License

Internal use only - Your Company
