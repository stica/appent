# Accounting Module - Setup Guide

Detaljno uputstvo za integraciju Accounting modula u vaš postojeći projekat.

## Preduslov

- ✅ Accounting.Domain projekat kreiran
- ✅ Accounting.Api projekat kreiran
- ✅ Projekti dodati u Solution
- ✅ SQL skripte kreirane

## Korak 1: Dodavanje Project References u AppContainer

Otvorite `AppContainer/AppContainer.csproj` i dodajte:

```xml
<ItemGroup>
  <ProjectReference Include="..\Modules\Accounting\Accounting.Api\Accounting.Api.csproj" />
</ItemGroup>
```

## Korak 2: Izvršavanje Database Skripti

### Opcija A: Korišćenje SQLCMD

```bash
# Navigirajte do Database foldera
cd Database

# Izvršite schema script
sqlcmd -S localhost -d YourDatabaseName -i Accounting_Schema.sql

# Izvršite seed data script
sqlcmd -S localhost -d YourDatabaseName -i Accounting_SeedData.sql
```

### Opcija B: Korišćenje SQL Server Management Studio (SSMS)

1. Otvorite SSMS
2. Konektujte se na vašu bazu
3. Otvorite `Database/Accounting_Schema.sql`
4. Izvršite script (F5)
5. Otvorite `Database/Accounting_SeedData.sql`
6. Izvršite script (F5)

### Verifikacija

Provjerite da li su tabele kreirane:

```sql
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'accounting'
ORDER BY TABLE_NAME
```

Trebalo bi da vidite:
- accounting.Invoice
- accounting.Konto
- accounting.KufEntry
- accounting.LineItem
- accounting.Supplier
- accounting.User

## Korak 3: Update appSettings.json

Otvorite `AppContainer/appSettings.json` i dodajte/ažurirajte:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SnpDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "your-super-secret-key-at-least-32-chars-long!",
    "ExpiresInMinutes": 60,
    "Issuer": "AccountingApp",
    "Audience": "AccountingAppUsers"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:8100",
      "capacitor://localhost",
      "ionic://localhost",
      "http://localhost:4200"
    ]
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

**VAŽNO:** Zamijenite `your-super-secret-key-at-least-32-chars-long!` sa vašim stvarnim secret key-em!

## Korak 4: Update Startup.cs

Otvorite `AppContainer/Startup.cs` i dodajte:

### 4.1 Using Statements (na vrhu fajla)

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
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
```

### 4.2 ConfigureServices Method

Dodajte u `ConfigureServices` metodu:

```csharp
public void ConfigureServices(IServiceCollection services)
{
    // ... postojeći servisi ...

    // ====================
    // ACCOUNTING MODULE
    // ====================

    // Managers (Singleton jer koriste BaseManager pattern)
    services.AddSingleton<IAuthManager, AuthManager>();
    services.AddSingleton<IInvoiceManager, InvoiceManager>();
    services.AddSingleton<IKontoManager, KontoManager>();
    services.AddSingleton<IKufManager, KufManager>();
    services.AddSingleton<ISupplierManager, SupplierManager>();

    // Services
    services.AddSingleton<IJwtService, JwtService>();

    // AutoMapper - Accounting Profile
    services.AddAutoMapper(typeof(Accounting.Api.Bootstraper));

    // JWT Authentication
    var jwtSecret = Configuration["JwtSettings:Secret"];
    if (string.IsNullOrEmpty(jwtSecret))
        throw new InvalidOperationException("JWT Secret is not configured in appsettings.json");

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
                    Encoding.UTF8.GetBytes(jwtSecret)
                )
            };
        });

    // CORS
    var allowedOrigins = Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                         ?? new[] { "http://localhost:8100" };

    services.AddCors(options =>
    {
        options.AddDefaultPolicy(builder =>
        {
            builder.WithOrigins(allowedOrigins)
                   .AllowAnyMethod()
                   .AllowAnyHeader()
                   .AllowCredentials();
        });
    });

    // GraphQL - Dodajte AccountingQueries i AccountingMutations
    services.AddGraphQLServer()
        // ... postojeći query/mutation types ...
        .AddQueryType<AccountingQueries>()     // ← DODATI
        .AddMutationType<AccountingMutations>() // ← DODATI
        .AddAuthorization();
}
```

### 4.3 Configure Method

Dodajte u `Configure` metodu (PRIJE `app.UseRouting()`):

```csharp
public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
{
    if (env.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }

    // CORS mora biti PRIJE Routing
    app.UseCors();  // ← DODATI

    app.UseRouting();

    // Authentication i Authorization POSLIJE Routing
    app.UseAuthentication();  // ← DODATI
    app.UseAuthorization();   // ← DODATI

    app.UseEndpoints(endpoints =>
    {
        endpoints.MapGraphQL();
        endpoints.MapControllers();
    });
}
```

## Korak 5: Build & Run

```bash
# Build Accounting.Domain
dotnet build Modules/Accounting/Accounting.Domain/Accounting.Domain.csproj

# Build Accounting.Api
dotnet build Modules/Accounting/Accounting.Api/Accounting.Api.csproj

# Build AppContainer
dotnet build AppContainer/AppContainer.csproj

# Run aplikaciju
dotnet run --project AppContainer/AppContainer.csproj
```

## Korak 6: Testiranje API-ja

### 6.1 Test GraphQL Playground

Otvorite browser:
```
http://localhost:5000/graphql/
```

### 6.2 Test Login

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
      companyName
      role
    }
  }
}
```

Trebalo bi da dobijete JWT token.

### 6.3 Test Authenticated Query

Kopirajte token iz prethodnog odgovora, zatim:

**Headers** (u GraphQL Playground):
```json
{
  "Authorization": "Bearer YOUR_JWT_TOKEN_HERE"
}
```

**Query:**
```graphql
query {
  getKontos {
    code
    name
    category
  }
}
```

Trebalo bi da dobijete listu kontnih pozicija.

## Korak 7: Verifikacija

Provjerite da li sve radi:

✅ **Database:**
```sql
-- Provjera korisnika
SELECT * FROM [accounting].[User]

-- Provjera kontos
SELECT COUNT(*) FROM [accounting].[Konto]  -- Trebalo bi ~40+

-- Provjera suppliers
SELECT * FROM [accounting].[Supplier]
```

✅ **GraphQL Queries:**
- Login radi
- GetKontos vraća podatke
- GetSuppliers vraća podatke

✅ **GraphQL Mutations:**
- CreateInvoice kreira fakturu
- UploadInvoiceImage vraća uploadId

## Troubleshooting

### Problem: "JWT Secret is not configured"

**Rješenje:** Provjerite da li je `JwtSettings:Secret` postavljen u `appsettings.json` i da je najmanje 32 karaktera dug.

### Problem: "Cannot find type AccountingQueries"

**Rješenje:** Provjerite da li ste dodali project reference u AppContainer:
```bash
dotnet add AppContainer/AppContainer.csproj reference Modules/Accounting/Accounting.Api/Accounting.Api.csproj
```

### Problem: "Invalid object name 'accounting.User'"

**Rješenje:** Izvršite `Accounting_Schema.sql` skriptu.

### Problem: "CORS policy blocked"

**Rješenje:** Dodajte origin vaše Ionic aplikacije u `appsettings.json` → `Cors:AllowedOrigins`.

### Problem: "BCrypt password verification fails"

**Rješenje:** Password hash u seed data je placeholder. Kreirajte pravi hash:

```csharp
var hash = BCrypt.Net.BCrypt.HashPassword("admin123");
Console.WriteLine(hash);
```

Zatim ažurirajte `Accounting_SeedData.sql` sa pravim hash-om.

## Ionic App Integration

### Install Dependencies

```bash
npm install @apollo/client graphql
```

### Apollo Client Setup

```typescript
import { ApolloClient, InMemoryCache, createHttpLink } from '@apollo/client';
import { setContext } from '@apollo/client/link/context';

const httpLink = createHttpLink({
  uri: 'http://localhost:5000/graphql',
});

const authLink = setContext((_, { headers }) => {
  const token = localStorage.getItem('token');
  return {
    headers: {
      ...headers,
      authorization: token ? `Bearer ${token}` : "",
    }
  }
});

export const apolloClient = new ApolloClient({
  link: authLink.concat(httpLink),
  cache: new InMemoryCache()
});
```

### Example Login Service

```typescript
import { gql } from '@apollo/client';
import { apolloClient } from './apollo-client';

const LOGIN_MUTATION = gql`
  mutation Login($username: String!, $password: String!) {
    login(request: { username: $username, password: $password }) {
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
`;

export async function login(username: string, password: string) {
  const result = await apolloClient.mutate({
    mutation: LOGIN_MUTATION,
    variables: { username, password }
  });

  const { token, user } = result.data.login;
  localStorage.setItem('token', token);
  localStorage.setItem('user', JSON.stringify(user));

  return user;
}
```

## Gotovo!

Vaš Accounting modul je sada potpuno integriran. 🎉

Za dodatne upite i dokumentaciju, pogledajte:
- `README.md` - API dokumentacija
- `Database/Accounting_Schema.sql` - Database schema
- `Database/Accounting_SeedData.sql` - Test podaci

