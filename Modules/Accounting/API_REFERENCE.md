# Accounting API - Complete GraphQL Reference

## Base URL

```
GraphQL Endpoint: http://localhost:5000/graphql
```

## Authentication

Svi zahtjevi (osim login i register) zahtijevaju JWT token u Authorization header-u:

```
Authorization: Bearer YOUR_JWT_TOKEN
```

---

## Mutations

### Auth

#### 1. Login

**Description:** Autentifikacija korisnika i dobijanje JWT tokena.

```graphql
mutation Login($username: String!, $password: String!) {
  login(request: { username: $username, password: $password }) {
    token
    expiresIn
    user {
      id
      username
      email
      companyName
      jibPib
      role
      createdAt
    }
  }
}
```

**Variables:**
```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Response:**
```json
{
  "data": {
    "login": {
      "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
      "expiresIn": 3600,
      "user": {
        "id": 1,
        "username": "admin",
        "email": "[email protected]",
        "companyName": "Test Company d.o.o.",
        "jibPib": "123456789",
        "role": "Admin",
        "createdAt": "2025-01-05T10:00:00Z"
      }
    }
  }
}
```

---

#### 2. Register

**Description:** Registracija novog korisnika.

```graphql
mutation Register($request: RegisterRequest!) {
  register(request: $request) {
    token
    expiresIn
    user {
      id
      username
      email
      companyName
      jibPib
      role
    }
  }
}
```

**Variables:**
```json
{
  "request": {
    "username": "newuser",
    "email": "[email protected]",
    "password": "password123",
    "companyName": "My Company d.o.o.",
    "jibPib": "987654321"
  }
}
```

---

### Invoices

#### 3. Upload Invoice Image

**Description:** Upload slike fakture (base64).

```graphql
mutation UploadInvoiceImage($userId: Int!, $request: UploadRequest!) {
  uploadInvoiceImage(userId: $userId, request: $request) {
    uploadId
    message
  }
}
```

**Variables:**
```json
{
  "userId": 1,
  "request": {
    "image": "iVBORw0KGgoAAAANSUhEUgAA..."
  }
}
```

**Response:**
```json
{
  "data": {
    "uploadInvoiceImage": {
      "uploadId": "550e8400-e29b-41d4-a716-446655440000",
      "message": "Invoice image uploaded successfully"
    }
  }
}
```

---

#### 4. Create Invoice

**Description:** Kreiranje nove fakture.

```graphql
mutation CreateInvoice($userId: Int!, $request: CreateInvoiceRequest!) {
  createInvoice(userId: $userId, request: $request)
}
```

**Variables:**
```json
{
  "userId": 1,
  "request": {
    "uploadId": "550e8400-e29b-41d4-a716-446655440000",
    "supplier": {
      "jibPib": "111222333",
      "name": "Elektro Distribucija d.o.o.",
      "address": "Bulevar oslobođenja 10",
      "city": "Sarajevo",
      "country": "BiH"
    },
    "customer": {
      "jibPib": "123456789",
      "name": "Test Company d.o.o.",
      "address": "Kralja Petra 5",
      "city": "Sarajevo",
      "country": "BiH"
    },
    "dates": {
      "issueDate": "2025-01-05T00:00:00Z",
      "bookingDate": "2025-01-05T00:00:00Z",
      "dueDate": "2025-02-05T00:00:00Z"
    },
    "lineItems": [
      {
        "kontoCode": "5110",
        "description": "Električna energija - Decembar 2024",
        "amount": 150.00,
        "vat": 17.00,
        "vatAmount": 25.50,
        "total": 175.50
      },
      {
        "kontoCode": "5100",
        "description": "Troškovi energije - ostalo",
        "amount": 50.00,
        "vat": 17.00,
        "vatAmount": 8.50,
        "total": 58.50
      }
    ],
    "totals": {
      "subtotal": 200.00,
      "vatTotal": 34.00,
      "total": 234.00
    },
    "status": "Draft"
  }
}
```

**Response:**
```json
{
  "data": {
    "createInvoice": 1
  }
}
```

---

#### 5. Update Invoice

**Description:** Izmjena postojeće fakture.

```graphql
mutation UpdateInvoice($request: UpdateInvoiceRequest!) {
  updateInvoice(request: $request)
}
```

**Variables:**
```json
{
  "request": {
    "id": 1,
    "supplier": { ... },
    "customer": { ... },
    "dates": { ... },
    "lineItems": [ ... ],
    "totals": { ... },
    "status": "Approved"
  }
}
```

---

#### 6. Delete Invoice

**Description:** Brisanje fakture.

```graphql
mutation DeleteInvoice($invoiceId: Int!) {
  deleteInvoice(invoiceId: $invoiceId)
}
```

**Variables:**
```json
{
  "invoiceId": 1
}
```

---

### KUF

#### 7. Create KUF Entry

**Description:** Kreiranje KUF unosa za fakturu.

```graphql
mutation CreateKufEntry($userId: Int!, $request: CreateKufEntryRequest!) {
  createKufEntry(userId: $userId, request: $request)
}
```

**Variables:**
```json
{
  "userId": 1,
  "request": {
    "invoiceId": 1,
    "entryDate": "2025-01-05T12:00:00Z",
    "notes": "Submitted to KUF system"
  }
}
```

---

### Supplier

#### 8. Create Supplier

**Description:** Kreiranje novog dobavljača.

```graphql
mutation CreateSupplier($command: CreateSupplierCommand!) {
  createSupplier(command: $command)
}
```

**Variables:**
```json
{
  "command": {
    "jibPib": "555666777",
    "name": "New Supplier d.o.o.",
    "address": "Main Street 10",
    "city": "Banja Luka",
    "country": "BiH"
  }
}
```

---

## Queries

### Invoices

#### 9. Get Invoice by ID

**Description:** Dohvatanje fakture po ID-u.

```graphql
query GetInvoice($id: Int!) {
  getInvoice(id: $id) {
    id
    uploadId
    supplier {
      id
      jibPib
      name
      address
      city
      country
    }
    customer {
      jibPib
      name
      address
      city
      country
    }
    dates {
      issueDate
      bookingDate
      dueDate
    }
    lineItems {
      id
      invoiceId
      konto {
        code
        name
      }
      description
      amount
      vat
      vatAmount
      total
    }
    totals {
      subtotal
      vatTotal
      total
    }
    status
    createdAt
    updatedAt
  }
}
```

**Variables:**
```json
{
  "id": 1
}
```

---

#### 10. Get Invoices (Paginated)

**Description:** Dohvatanje liste faktura sa paginacijom.

```graphql
query GetInvoices($userId: Int!, $page: Int!, $size: Int!, $status: String) {
  getInvoices(userId: $userId, page: $page, size: $size, status: $status) {
    items {
      id
      uploadId
      supplier {
        jibPib
        name
        city
      }
      customer {
        name
        jibPib
      }
      dates {
        issueDate
        bookingDate
        dueDate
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

**Variables:**
```json
{
  "userId": 1,
  "page": 0,
  "size": 20,
  "status": "Draft"
}
```

**Status Options:**
- `"Draft"`
- `"Pending"`
- `"Approved"`
- `"Rejected"`
- `"Booked"`
- `null` (all statuses)

---

#### 11. Parse Uploaded Invoice (OCR)

**Description:** Parsiranje uploadovane slike fakture.

```graphql
query ParseUploadedInvoice($uploadId: String!) {
  parseUploadedInvoice(uploadId: $uploadId) {
    supplier {
      jibPib
      name
      address
      city
      country
    }
    customer {
      jibPib
      name
      address
      city
      country
    }
    dates {
      issueDate
      bookingDate
      dueDate
    }
    lineItems {
      konto {
        code
        name
      }
      description
      amount
      vat
      vatAmount
      total
    }
    totals {
      subtotal
      vatTotal
      total
    }
  }
}
```

**Variables:**
```json
{
  "uploadId": "550e8400-e29b-41d4-a716-446655440000"
}
```

**Note:** Trenutno vraća mock podatke. OCR integracija u planu.

---

### Konto

#### 12. Get All Kontos

**Description:** Dohvatanje svih kontnih pozicija.

```graphql
query GetKontos {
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

---

#### 13. Search Kontos

**Description:** Pretraga kontnih pozicija.

```graphql
query SearchKontos($query: String!) {
  searchKontos(query: $query) {
    id
    code
    name
    category
    isFrequentlyUsed
    usageCount
  }
}
```

**Variables:**
```json
{
  "query": "5110"
}
```

Search po Code ili Name (wildcard).

---

#### 14. Get Konto by Code

**Description:** Dohvatanje konta po kodu.

```graphql
query GetKontoByCode($code: String!) {
  getKontoByCode(code: $code) {
    id
    code
    name
    category
    isFrequentlyUsed
    usageCount
  }
}
```

**Variables:**
```json
{
  "code": "5110"
}
```

---

#### 15. Get Most Used Kontos

**Description:** Najčešće korišteni kontovi.

```graphql
query GetMostUsedKontos($limit: Int!) {
  getMostUsedKontos(limit: $limit) {
    id
    code
    name
    category
    usageCount
  }
}
```

**Variables:**
```json
{
  "limit": 10
}
```

---

### Supplier

#### 16. Get Supplier by JIB

**Description:** Dohvatanje dobavljača po JIB/PIB broju.

```graphql
query GetSupplierByJib($jibPib: String!) {
  getSupplierByJib(jibPib: $jibPib) {
    id
    jibPib
    name
    address
    city
    country
  }
}
```

**Variables:**
```json
{
  "jibPib": "111222333"
}
```

---

#### 17. Get All Suppliers

**Description:** Dohvatanje svih dobavljača.

```graphql
query GetSuppliers {
  getSuppliers {
    id
    jibPib
    name
    address
    city
    country
  }
}
```

---

### KUF

#### 18. Get KUF Entries by Invoice

**Description:** Dohvatanje KUF unosa za određenu fakturu.

```graphql
query GetKufEntriesByInvoice($invoiceId: Int!) {
  getKufEntriesByInvoice(invoiceId: $invoiceId) {
    id
    invoiceId
    entryDate
    status
    notes
    createdAt
  }
}
```

**Variables:**
```json
{
  "invoiceId": 1
}
```

---

### User

#### 19. Get User

**Description:** Dohvatanje korisnika po ID-u.

```graphql
query GetUser($userId: Int!) {
  getUser(userId: $userId) {
    id
    username
    email
    companyName
    jibPib
    role
    createdAt
  }
}
```

**Variables:**
```json
{
  "userId": 1
}
```

---

## Error Handling

Svi API pozivi mogu vratiti greške u standardnom GraphQL formatu:

```json
{
  "errors": [
    {
      "message": "Invalid username or password",
      "locations": [...],
      "path": ["login"]
    }
  ]
}
```

### Common Error Messages

| Error Message | Description |
|--------------|-------------|
| `"Invalid username or password"` | Login credentials are incorrect |
| `"Username or email already exists"` | Registration failed, user exists |
| `"Invoice with ID {id} not found"` | Invoice doesn't exist |
| `"Supplier with JIB/PIB {jib} already exists"` | Supplier already in database |
| `"JWT Secret is not configured"` | Server configuration error |

---

## Rate Limiting

Trenutno nema rate limitinga. Može se dodati u budućnosti.

---

## Pagination

Pagination query primjer:

```graphql
query {
  getInvoices(userId: 1, page: 0, size: 20) {
    items { ... }
    total    # Ukupan broj faktura
    page     # Trenutna stranica (0-indexed)
    size     # Broj po stranici
  }
}
```

**Računanje stranica:**
```
Total Pages = Math.ceil(total / size)
Has Next = (page + 1) * size < total
Has Previous = page > 0
```

---

## Status Enums

### InvoiceStatus
```
1 = Draft
2 = Pending
3 = Approved
4 = Rejected
5 = Booked
```

### UserRole
```
1 = Admin
2 = User
3 = Accountant
```

### KufEntryStatus
```
1 = Pending
2 = Submitted
3 = Approved
4 = Rejected
```

---

## GraphQL Schema (Excerpt)

```graphql
type User {
  id: Int!
  username: String!
  email: String!
  companyName: String!
  jibPib: String!
  role: String!
  createdAt: DateTime!
}

type Invoice {
  id: Int!
  uploadId: String
  supplier: SupplierDto!
  customer: CustomerDto!
  dates: InvoiceDatesDto!
  lineItems: [LineItemResponse!]!
  totals: InvoiceTotalsDto!
  status: String!
  createdAt: DateTime!
  updatedAt: DateTime
}

type Query {
  getInvoice(id: Int!): InvoiceResponse
  getInvoices(userId: Int!, page: Int!, size: Int!, status: String): InvoicePageResponse!
  getKontos: [KontoResponse!]!
  searchKontos(query: String!): [KontoResponse!]!
  getSupplierByJib(jibPib: String!): SupplierResponse
  # ... more queries
}

type Mutation {
  login(request: LoginRequest!): AuthResponse!
  register(request: RegisterRequest!): AuthResponse!
  createInvoice(userId: Int!, request: CreateInvoiceRequest!): Int!
  updateInvoice(request: UpdateInvoiceRequest!): Boolean!
  deleteInvoice(invoiceId: Int!): Boolean!
  # ... more mutations
}
```

---

## Testiranje u GraphQL Playground

Otvorite browser:
```
http://localhost:5000/graphql/
```

Koristite **DOCS** tab da vidite kompletnu schema.

---

## Changelog

### v1.0.0 (2025-01-05)
- Initial release
- Authentication (Login, Register)
- Invoice management (CRUD, Upload, OCR placeholder)
- Konto management
- Supplier lookup
- KUF entries

---

## Support

Za dodatna pitanja ili bug reports:
- Pogledajte README.md
- Kontaktirajte development team

