# REST API Conversion Summary

## ✅ Šta je promijenjeno

Original Accounting modul je bio kreiran sa **GraphQL API-jem**. Sada je konvertovan u **REST API** po uzoru na postojeći Security.Api.Public projekat.

---

## 📝 Promjene

### 1. **Project Dependencies Updated**

**Prije (GraphQL):**
```xml
<PackageReference Include="HotChocolate.AspNetCore" Version="14.2.0" />
<PackageReference Include="HotChocolate.Data" Version="14.2.0" />
<PackageReference Include="HotChocolate.Types" Version="14.2.0" />
<PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="8.2.1" />
<PackageReference Include="Microsoft.IdentityModel.Tokens" Version="8.2.1" />
```

**Nakon (REST API):**
```xml
<PackageReference Include="Microsoft.AspNetCore.Mvc.Core" Version="2.2.5" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.ViewFeatures" Version="2.2.0" />
<PackageReference Include="NLog.Extensions.Logging" Version="5.2.2" />
```

### 2. **GraphQL Files Removed**

Obrisani fajlovi:
- ❌ `GraphQL/Queries/AccountingQueries.cs`
- ❌ `GraphQL/Mutations/AccountingMutations.cs`
- ❌ `Services/IJwtService.cs`
- ❌ `Services/JwtService.cs`

### 3. **REST Controllers Created**

Novi kontroleri (po uzoru na Security modul):

✅ **AuthController.cs** (`/api/auth`)
- `POST /api/auth/login` - Login
- `POST /api/auth/register` - Register
- `GET /api/auth/user/{userId}` - Get User

✅ **InvoicesController.cs** (`/api/invoices`)
- `POST /api/invoices/upload` - Upload image
- `GET /api/invoices/parse/{uploadId}` - Parse invoice (OCR)
- `GET /api/invoices` - Get all invoices (paginated)
- `GET /api/invoices/{id}` - Get invoice by ID
- `POST /api/invoices` - Create invoice
- `PUT /api/invoices/{id}` - Update invoice
- `DELETE /api/invoices/{id}` - Delete invoice

✅ **KontoController.cs** (`/api/konto`)
- `GET /api/konto` - Get all kontos
- `GET /api/konto/search?q={query}` - Search kontos
- `GET /api/konto/{code}` - Get konto by code
- `GET /api/konto/most-used` - Get most used kontos

✅ **KufController.cs** (`/api/kuf`)
- `POST /api/kuf/entries` - Create KUF entry
- `GET /api/kuf/entries/invoice/{invoiceId}` - Get KUF entries

✅ **SuppliersController.cs** (`/api/suppliers`)
- `GET /api/suppliers/by-jib/{jib}` - Get supplier by JIB
- `GET /api/suppliers` - Get all suppliers
- `POST /api/suppliers` - Create supplier

### 4. **Controller Pattern**

Svi kontroleri naslijeđuju `BaseController` iz `Start.Infrastructure`:

```csharp
using Start.Infrastructure;

[Authorize]
[Route("api/...")]
[ApiController]
public class XyzController : BaseController
{
    // ...
}
```

**AllowAnonymous** za login i register:
```csharp
[AllowAnonymous]
[HttpPost("login")]
public async Task<IActionResult> Login([FromBody] LoginRequest request)
```

### 5. **AutoMapper Ostao Isti**

`Bootstraper.cs` nije promijenjen - isti mappings između Views i Responses.

### 6. **DTOs, Requests, Responses Ostali Isti**

Svi modeli u `Contract/` folderu ostaju identični.

---

## 🔄 Migracija sa GraphQL na REST

### GraphQL Query → REST GET

**Prije:**
```graphql
query {
  getInvoices(userId: 1, page: 0, size: 20) {
    items { id, status }
    total
  }
}
```

**Nakon:**
```bash
GET /api/invoices?userId=1&page=0&size=20
```

### GraphQL Mutation → REST POST/PUT/DELETE

**Prije:**
```graphql
mutation {
  createInvoice(userId: 1, request: { ... })
}
```

**Nakon:**
```bash
POST /api/invoices?userId=1
Body: { ... }
```

---

## 📚 Nova Dokumentacija

✅ **REST_API.md** - Kompletna REST API dokumentacija sa svim endpointima
✅ **RESTAPI_CONVERSION.md** - Ovaj fajl (šta je promijenjeno)

**Stara dokumentacija (za referencu):**
- ❌ API_REFERENCE.md (GraphQL) - zastarjelo
- ❌ FRONTEND_INTEGRATION.md (Apollo Client) - zastarjelo

---

## 🚀 Kako testirati REST API

### 1. Postman

Importujte endpointe iz `REST_API.md`

### 2. cURL

```bash
# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'

# Get Invoices
curl -X GET "http://localhost:5000/api/invoices?userId=1&page=0&size=20" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### 3. Swagger (Opciono)

Možete dodati Swagger UI:

```csharp
// Startup.cs
services.AddSwaggerGen();

app.UseSwagger();
app.UseSwaggerUI();
```

---

## ✨ Što je ostalo ISTO

- ✅ Domain Layer (Entities, Commands, Views, Managers) - **bez izmjena**
- ✅ Database Schema - **bez izmjena**
- ✅ Business Logic - **bez izmjena**
- ✅ AutoMapper mappings - **bez izmjena**
- ✅ DTOs, Requests, Responses - **bez izmjena**

---

## 📊 Poređenje

| Aspekt | GraphQL | REST API |
|--------|---------|----------|
| Endpoint Count | 1 (`/graphql`) | 19 endpoints |
| Request Format | GraphQL query | HTTP verbs + JSON |
| Response Format | Configurable | Fixed struktura |
| Documentation | GraphQL schema | REST_API.md |
| Client Library | Apollo Client | Fetch / Axios |
| Caching | Apollo cache | Standard HTTP cache |
| Security | Same (JWT) | Same (JWT) |
| Performance | Customizable | Standard |

---

## 🔧 Integration sa AppContainer

Registracija u `Startup.cs` ostaje ista:

```csharp
// Register Managers
services.AddSingleton<IAuthManager, AuthManager>();
services.AddSingleton<IInvoiceManager, InvoiceManager>();
services.AddSingleton<IKontoManager, KontoManager>();
services.AddSingleton<IKufManager, KufManager>();
services.AddSingleton<ISupplierManager, SupplierManager>();

// AutoMapper
services.AddAutoMapper(typeof(Accounting.Api.Bootstraper));

// Controllers će automatski biti registrovani sa AddControllers()
```

**NAPOMENA:** Uklonite GraphQL registraciju iz Startup.cs ako je dodana:
```csharp
// REMOVE THIS:
services.AddGraphQLServer()
    .AddQueryType<AccountingQueries>()
    .AddMutationType<AccountingMutations>();
```

---

## ✅ Conversion Complete!

REST API je sada potpuno funkcionalan i slijedi isti pattern kao postojeći Security modul.

Za detalje API-ja, pogledajte: **[REST_API.md](REST_API.md)**

