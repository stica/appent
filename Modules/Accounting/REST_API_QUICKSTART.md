# REST API Quick Start

Brzi start za testiranje Accounting REST API-ja.

## 🚀 Setup

### 1. Start Application

```bash
cd AppContainer
dotnet run
```

API će biti dostupan na: `http://localhost:5000`

---

## 📝 Test Credentials

```
Username: admin
Password: admin123
```

---

## 🧪 Test sa cURL

### 1. Login

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "admin",
    "password": "admin123"
  }'
```

**Response:**
```json
{
  "token": "...",
  "expiresIn": 3600,
  "user": {
    "id": 1,
    "username": "admin",
    "email": "[email protected]",
    "role": "Admin"
  }
}
```

**Sačuvajte token!**

---

### 2. Get All Kontos

```bash
TOKEN="your_token_here"

curl -X GET http://localhost:5000/api/konto \
  -H "Authorization: Bearer $TOKEN"
```

---

### 3. Create Invoice

```bash
curl -X POST "http://localhost:5000/api/invoices?userId=1" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "supplier": {
      "jibPib": "111222333",
      "name": "Elektro Distribucija d.o.o.",
      "address": "Bulevar 10",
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
  }'
```

---

### 4. Get Invoices (Paginated)

```bash
curl -X GET "http://localhost:5000/api/invoices?userId=1&page=0&size=20" \
  -H "Authorization: Bearer $TOKEN"
```

---

### 5. Get Invoice by ID

```bash
curl -X GET http://localhost:5000/api/invoices/1 \
  -H "Authorization: Bearer $TOKEN"
```

---

### 6. Search Kontos

```bash
curl -X GET "http://localhost:5000/api/konto/search?q=5110" \
  -H "Authorization: Bearer $TOKEN"
```

---

### 7. Get Supplier by JIB

```bash
curl -X GET http://localhost:5000/api/suppliers/by-jib/111222333 \
  -H "Authorization: Bearer $TOKEN"
```

---

### 8. Create KUF Entry

```bash
curl -X POST "http://localhost:5000/api/kuf/entries?userId=1" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "invoiceId": 1,
    "entryDate": "2025-01-05T12:00:00Z",
    "notes": "Submitted to KUF system"
  }'
```

---

## 🧪 Test sa Postman

### Import Collection

1. Otvorite Postman
2. Kliknite **Import**
3. Kreirajte novu kolekciju "Accounting API"
4. Dodajte base URL: `http://localhost:5000`

### Setup Authorization

1. Kolekcija → Authorization tab
2. Type: **Bearer Token**
3. Token: `{{token}}` (kreirajte environment variable)

### Add Requests

#### Login (No Auth)
```
POST {{baseUrl}}/api/auth/login
Body (raw JSON):
{
  "username": "admin",
  "password": "admin123"
}

Tests:
pm.environment.set("token", pm.response.json().token);
```

#### Get Invoices (With Auth)
```
GET {{baseUrl}}/api/invoices?userId=1&page=0&size=20
Authorization: Inherit from parent (Bearer Token)
```

---

## 🧪 Test sa JavaScript/Fetch

```javascript
// Login
const loginResponse = await fetch('http://localhost:5000/api/auth/login', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    username: 'admin',
    password: 'admin123'
  })
});

const { token } = await loginResponse.json();

// Get Invoices
const invoicesResponse = await fetch(
  'http://localhost:5000/api/invoices?userId=1&page=0&size=20',
  {
    headers: {
      'Authorization': `Bearer ${token}`
    }
  }
);

const invoices = await invoicesResponse.json();
console.log(invoices);
```

---

## 🧪 Test sa Axios (Node.js)

```javascript
const axios = require('axios');

const BASE_URL = 'http://localhost:5000/api';

async function test() {
  // Login
  const loginRes = await axios.post(`${BASE_URL}/auth/login`, {
    username: 'admin',
    password: 'admin123'
  });

  const token = loginRes.data.token;

  // Get Invoices
  const invoicesRes = await axios.get(`${BASE_URL}/invoices`, {
    params: { userId: 1, page: 0, size: 20 },
    headers: { 'Authorization': `Bearer ${token}` }
  });

  console.log(invoicesRes.data);

  // Create Invoice
  const createRes = await axios.post(
    `${BASE_URL}/invoices?userId=1`,
    {
      supplier: { /* ... */ },
      customer: { /* ... */ },
      // ...
    },
    {
      headers: { 'Authorization': `Bearer ${token}` }
    }
  );

  console.log('Created invoice:', createRes.data.invoiceId);
}

test();
```

---

## 📊 Available Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/login` | Login |
| POST | `/api/auth/register` | Register |
| GET | `/api/auth/user/{id}` | Get user |
| POST | `/api/invoices/upload` | Upload image |
| GET | `/api/invoices/parse/{uploadId}` | Parse invoice |
| GET | `/api/invoices` | Get invoices (paginated) |
| GET | `/api/invoices/{id}` | Get invoice by ID |
| POST | `/api/invoices` | Create invoice |
| PUT | `/api/invoices/{id}` | Update invoice |
| DELETE | `/api/invoices/{id}` | Delete invoice |
| GET | `/api/konto` | Get all kontos |
| GET | `/api/konto/search` | Search kontos |
| GET | `/api/konto/{code}` | Get konto by code |
| GET | `/api/konto/most-used` | Get most used kontos |
| POST | `/api/kuf/entries` | Create KUF entry |
| GET | `/api/kuf/entries/invoice/{id}` | Get KUF entries |
| GET | `/api/suppliers/by-jib/{jib}` | Get supplier by JIB |
| GET | `/api/suppliers` | Get all suppliers |
| POST | `/api/suppliers` | Create supplier |

---

## ✅ Success!

Za detaljnu dokumentaciju, pogledajte: **[REST_API.md](REST_API.md)**

