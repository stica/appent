# Accounting REST API Documentation

Complete REST API documentation for the Accounting module.

## Base URL

```
http://localhost:5000/api
```

## Authentication

Most endpoints require JWT authentication. Include the token in the Authorization header:

```
Authorization: Bearer YOUR_JWT_TOKEN
```

---

## Auth Endpoints

### 1. Login

**POST** `/api/auth/login`

**Description:** Authenticate user and receive JWT token.

**Request Body:**
```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Response:**
```json
{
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
```

---

### 2. Register

**POST** `/api/auth/register`

**Description:** Register a new user.

**Request Body:**
```json
{
  "username": "newuser",
  "email": "[email protected]",
  "password": "password123",
  "companyName": "My Company d.o.o.",
  "jibPib": "987654321"
}
```

**Response:** Same as Login

---

### 3. Get User

**GET** `/api/auth/user/{userId}`

**Description:** Get user by ID.

**Response:**
```json
{
  "id": 1,
  "username": "admin",
  "email": "[email protected]",
  "companyName": "Test Company d.o.o.",
  "jibPib": "123456789",
  "role": "Admin",
  "createdAt": "2025-01-05T10:00:00Z"
}
```

---

## Invoice Endpoints

### 4. Upload Invoice Image

**POST** `/api/invoices/upload?userId={userId}`

**Description:** Upload invoice image (base64).

**Request Body:**
```json
{
  "image": "iVBORw0KGgoAAAANSUhEUgAA..."
}
```

**Response:**
```json
{
  "uploadId": "550e8400-e29b-41d4-a716-446655440000",
  "message": "Invoice image uploaded successfully"
}
```

---

### 5. Parse Uploaded Invoice (OCR)

**GET** `/api/invoices/parse/{uploadId}`

**Description:** Parse uploaded invoice using OCR.

**Response:**
```json
{
  "id": 0,
  "uploadId": "550e8400-e29b-41d4-a716-446655440000",
  "supplier": { ... },
  "customer": { ... },
  "dates": { ... },
  "lineItems": [ ... ],
  "totals": { ... },
  "status": "Draft"
}
```

---

### 6. Get Invoices (Paginated)

**GET** `/api/invoices?userId={userId}&page={page}&size={size}&status={status}`

**Description:** Get user's invoices with pagination.

**Query Parameters:**
- `userId` (required): User ID
- `page` (optional): Page number (default: 0)
- `size` (optional): Page size (default: 20)
- `status` (optional): Filter by status (Draft, Pending, Approved, Rejected, Booked)

**Response:**
```json
{
  "items": [
    {
      "id": 1,
      "uploadId": "...",
      "supplier": {
        "jibPib": "111222333",
        "name": "Elektro Distribucija d.o.o.",
        "address": "Bulevar 10",
        "city": "Sarajevo",
        "country": "BiH"
      },
      "customer": { ... },
      "dates": {
        "issueDate": "2025-01-05T00:00:00Z",
        "bookingDate": "2025-01-05T00:00:00Z",
        "dueDate": "2025-02-05T00:00:00Z"
      },
      "lineItems": [
        {
          "id": 1,
          "invoiceId": 1,
          "konto": {
            "code": "5110",
            "name": "Troškovi električne energije"
          },
          "description": "Električna energija - Decembar 2024",
          "amount": 150.00,
          "vat": 17.00,
          "vatAmount": 25.50,
          "total": 175.50
        }
      ],
      "totals": {
        "subtotal": 200.00,
        "vatTotal": 34.00,
        "total": 234.00
      },
      "status": "Draft",
      "createdAt": "2025-01-05T10:00:00Z",
      "updatedAt": null
    }
  ],
  "total": 1,
  "page": 0,
  "size": 20
}
```

---

### 7. Get Invoice by ID

**GET** `/api/invoices/{id}`

**Description:** Get single invoice by ID.

**Response:** Same as single item in GetInvoices

---

### 8. Create Invoice

**POST** `/api/invoices?userId={userId}`

**Description:** Create a new invoice.

**Request Body:**
```json
{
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
    }
  ],
  "totals": {
    "subtotal": 150.00,
    "vatTotal": 25.50,
    "total": 175.50
  },
  "status": "Draft"
}
```

**Response:**
```json
{
  "invoiceId": 1
}
```

---

### 9. Update Invoice

**PUT** `/api/invoices/{id}`

**Description:** Update an existing invoice.

**Request Body:** Same as Create Invoice, but includes `id` field

**Response:**
```json
{
  "success": true
}
```

---

### 10. Delete Invoice

**DELETE** `/api/invoices/{id}`

**Description:** Delete an invoice.

**Response:**
```json
{
  "success": true
}
```

---

## Konto Endpoints

### 11. Get All Kontos

**GET** `/api/konto`

**Description:** Get all chart of accounts entries.

**Response:**
```json
[
  {
    "id": 1,
    "code": "5110",
    "name": "Troškovi električne energije",
    "category": "Rashodi",
    "isFrequentlyUsed": true,
    "usageCount": 5
  }
]
```

---

### 12. Search Kontos

**GET** `/api/konto/search?q={query}`

**Description:** Search kontos by code or name.

**Response:** Array of KontoResponse

---

### 13. Get Konto by Code

**GET** `/api/konto/{code}`

**Description:** Get konto by code.

**Response:** Single KontoResponse

---

### 14. Get Most Used Kontos

**GET** `/api/konto/most-used?limit={limit}`

**Description:** Get most frequently used kontos.

**Response:** Array of KontoResponse

---

## KUF Endpoints

### 15. Create KUF Entry

**POST** `/api/kuf/entries?userId={userId}`

**Description:** Submit invoice to KUF system.

**Request Body:**
```json
{
  "invoiceId": 1,
  "entryDate": "2025-01-05T12:00:00Z",
  "notes": "Submitted to KUF system"
}
```

**Response:**
```json
{
  "kufEntryId": 1
}
```

---

### 16. Get KUF Entries by Invoice

**GET** `/api/kuf/entries/invoice/{invoiceId}`

**Description:** Get all KUF entries for an invoice.

**Response:**
```json
[
  {
    "id": 1,
    "invoiceId": 1,
    "entryDate": "2025-01-05T12:00:00Z",
    "status": "Submitted",
    "notes": "Submitted to KUF system",
    "createdAt": "2025-01-05T12:00:00Z"
  }
]
```

---

## Supplier Endpoints

### 17. Get Supplier by JIB

**GET** `/api/suppliers/by-jib/{jib}`

**Description:** Get supplier by JIB/PIB number.

**Response:**
```json
{
  "id": 1,
  "jibPib": "111222333",
  "name": "Elektro Distribucija d.o.o.",
  "address": "Bulevar oslobođenja 10",
  "city": "Sarajevo",
  "country": "BiH"
}
```

---

### 18. Get All Suppliers

**GET** `/api/suppliers`

**Description:** Get all suppliers.

**Response:** Array of SupplierResponse

---

### 19. Create Supplier

**POST** `/api/suppliers`

**Description:** Create a new supplier.

**Request Body:**
```json
{
  "jibPib": "555666777",
  "name": "New Supplier d.o.o.",
  "address": "Main Street 10",
  "city": "Banja Luka",
  "country": "BiH"
}
```

**Response:**
```json
{
  "supplierId": 5
}
```

---

## Error Responses

All endpoints may return error responses:

**400 Bad Request:**
```json
"Error message describing the problem"
```

**401 Unauthorized:**
```json
"Invalid username or password."
```

**404 Not Found:**
```json
"Invoice with ID 123 not found."
```

**500 Internal Server Error:**
```json
"Internal server error message"
```

---

## Status Enums

### InvoiceStatus
- `Draft` - Invoice is being edited
- `Pending` - Invoice awaiting approval
- `Approved` - Invoice approved
- `Rejected` - Invoice rejected
- `Booked` - Invoice booked in accounting system

### UserRole
- `Admin` - Administrator
- `User` - Regular user
- `Accountant` - Accountant role

### KufEntryStatus
- `Pending` - KUF entry pending submission
- `Submitted` - KUF entry submitted
- `Approved` - KUF entry approved
- `Rejected` - KUF entry rejected

---

## Test User

Default test credentials:
- **Username:** `admin`
- **Password:** `admin123`

---

## Example: Complete Flow

### 1. Login
```bash
POST /api/auth/login
{
  "username": "admin",
  "password": "admin123"
}
# Save the token from response
```

### 2. Upload Invoice Image
```bash
POST /api/invoices/upload?userId=1
Authorization: Bearer {token}
{
  "image": "{base64_image}"
}
# Save uploadId
```

### 3. Parse Invoice (OCR)
```bash
GET /api/invoices/parse/{uploadId}
Authorization: Bearer {token}
```

### 4. Create Invoice
```bash
POST /api/invoices?userId=1
Authorization: Bearer {token}
{
  # Invoice data from parsed result
}
# Save invoiceId
```

### 5. Submit to KUF
```bash
POST /api/kuf/entries?userId=1
Authorization: Bearer {token}
{
  "invoiceId": 1,
  "entryDate": "2025-01-05T12:00:00Z"
}
```

### 6. Get Invoice List
```bash
GET /api/invoices?userId=1&page=0&size=20
Authorization: Bearer {token}
```

---

## Postman Collection

You can import this API into Postman:

1. Create new collection "Accounting API"
2. Set base URL: `http://localhost:5000/api`
3. Add auth token to collection authorization
4. Import endpoints from this documentation

---

## Support

For questions or issues, refer to:
- [README.md](README.md)
- [SETUP_GUIDE.md](SETUP_GUIDE.md)
- Development team

