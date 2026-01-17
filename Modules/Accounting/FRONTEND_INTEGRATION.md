# Frontend Integration Guide - Ionic/Angular

Quick reference za integraciju sa Accounting API-jem iz Ionic aplikacije.

## API Endpoint

```
GraphQL: http://localhost:5000/graphql
```

## Authentication Flow

### 1. Install Dependencies

```bash
npm install @apollo/client graphql
```

### 2. Apollo Client Setup

Create `src/services/apollo-client.ts`:

```typescript
import { ApolloClient, InMemoryCache, createHttpLink } from '@apollo/client';
import { setContext } from '@apollo/client/link/context';

const httpLink = createHttpLink({
  uri: 'http://localhost:5000/graphql',
});

const authLink = setContext((_, { headers }) => {
  const token = localStorage.getItem('authToken');
  return {
    headers: {
      ...headers,
      authorization: token ? `Bearer ${token}` : '',
    }
  };
});

export const apolloClient = new ApolloClient({
  link: authLink.concat(httpLink),
  cache: new InMemoryCache(),
});
```

### 3. Authentication Service

Create `src/services/auth.service.ts`:

```typescript
import { Injectable } from '@angular/core';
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
        jibPib
        role
      }
    }
  }
`;

const REGISTER_MUTATION = gql`
  mutation Register($request: RegisterRequest!) {
    register(request: $request) {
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

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  async login(username: string, password: string) {
    try {
      const result = await apolloClient.mutate({
        mutation: LOGIN_MUTATION,
        variables: { username, password }
      });

      const { token, user, expiresIn } = result.data.login;

      // Store token and user info
      localStorage.setItem('authToken', token);
      localStorage.setItem('user', JSON.stringify(user));
      localStorage.setItem('tokenExpiry',
        (Date.now() + expiresIn * 1000).toString()
      );

      return { success: true, user };
    } catch (error) {
      console.error('Login failed:', error);
      return { success: false, error: error.message };
    }
  }

  async register(userData: {
    username: string;
    email: string;
    password: string;
    companyName: string;
    jibPib: string;
  }) {
    try {
      const result = await apolloClient.mutate({
        mutation: REGISTER_MUTATION,
        variables: { request: userData }
      });

      const { token, user } = result.data.register;

      localStorage.setItem('authToken', token);
      localStorage.setItem('user', JSON.stringify(user));

      return { success: true, user };
    } catch (error) {
      return { success: false, error: error.message };
    }
  }

  logout() {
    localStorage.removeItem('authToken');
    localStorage.removeItem('user');
    localStorage.removeItem('tokenExpiry');
  }

  isAuthenticated(): boolean {
    const token = localStorage.getItem('authToken');
    const expiry = localStorage.getItem('tokenExpiry');

    if (!token || !expiry) return false;

    return Date.now() < parseInt(expiry);
  }

  getCurrentUser() {
    const userStr = localStorage.getItem('user');
    return userStr ? JSON.parse(userStr) : null;
  }
}
```

## Invoice Service

Create `src/services/invoice.service.ts`:

```typescript
import { Injectable } from '@angular/core';
import { gql } from '@apollo/client';
import { apolloClient } from './apollo-client';

const GET_INVOICES_QUERY = gql`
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
`;

const GET_INVOICE_QUERY = gql`
  query GetInvoice($id: Int!) {
    getInvoice(id: $id) {
      id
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
        id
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
`;

const CREATE_INVOICE_MUTATION = gql`
  mutation CreateInvoice($userId: Int!, $request: CreateInvoiceRequest!) {
    createInvoice(userId: $userId, request: $request)
  }
`;

const UPLOAD_IMAGE_MUTATION = gql`
  mutation UploadInvoiceImage($userId: Int!, $request: UploadRequest!) {
    uploadInvoiceImage(userId: $userId, request: $request) {
      uploadId
      message
    }
  }
`;

const PARSE_INVOICE_QUERY = gql`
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
`;

@Injectable({
  providedIn: 'root'
})
export class InvoiceService {

  async getInvoices(userId: number, page: number = 0, size: number = 20, status?: string) {
    const result = await apolloClient.query({
      query: GET_INVOICES_QUERY,
      variables: { userId, page, size, status },
      fetchPolicy: 'network-only'
    });
    return result.data.getInvoices;
  }

  async getInvoice(id: number) {
    const result = await apolloClient.query({
      query: GET_INVOICE_QUERY,
      variables: { id },
      fetchPolicy: 'network-only'
    });
    return result.data.getInvoice;
  }

  async createInvoice(userId: number, invoiceData: any) {
    const result = await apolloClient.mutate({
      mutation: CREATE_INVOICE_MUTATION,
      variables: { userId, request: invoiceData }
    });
    return result.data.createInvoice; // Returns invoiceId
  }

  async uploadImage(userId: number, base64Image: string) {
    const result = await apolloClient.mutate({
      mutation: UPLOAD_IMAGE_MUTATION,
      variables: {
        userId,
        request: { image: base64Image }
      }
    });
    return result.data.uploadInvoiceImage;
  }

  async parseUploadedInvoice(uploadId: string) {
    const result = await apolloClient.query({
      query: PARSE_INVOICE_QUERY,
      variables: { uploadId }
    });
    return result.data.parseUploadedInvoice;
  }
}
```

## Konto Service

Create `src/services/konto.service.ts`:

```typescript
import { Injectable } from '@angular/core';
import { gql } from '@apollo/client';
import { apolloClient } from './apollo-client';

const GET_KONTOS_QUERY = gql`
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
`;

const SEARCH_KONTOS_QUERY = gql`
  query SearchKontos($query: String!) {
    searchKontos(query: $query) {
      id
      code
      name
      category
    }
  }
`;

const GET_MOST_USED_QUERY = gql`
  query GetMostUsedKontos($limit: Int!) {
    getMostUsedKontos(limit: $limit) {
      code
      name
      usageCount
    }
  }
`;

@Injectable({
  providedIn: 'root'
})
export class KontoService {

  async getAllKontos() {
    const result = await apolloClient.query({
      query: GET_KONTOS_QUERY,
      fetchPolicy: 'cache-first' // Cache kontos for performance
    });
    return result.data.getKontos;
  }

  async searchKontos(query: string) {
    const result = await apolloClient.query({
      query: SEARCH_KONTOS_QUERY,
      variables: { query }
    });
    return result.data.searchKontos;
  }

  async getMostUsed(limit: number = 10) {
    const result = await apolloClient.query({
      query: GET_MOST_USED_QUERY,
      variables: { limit }
    });
    return result.data.getMostUsedKontos;
  }
}
```

## TypeScript Interfaces

Create `src/models/invoice.models.ts`:

```typescript
export interface User {
  id: number;
  username: string;
  email: string;
  companyName: string;
  jibPib: string;
  role: 'Admin' | 'User' | 'Accountant';
}

export interface Supplier {
  jibPib: string;
  name: string;
  address: string;
  city: string;
  country: string;
}

export interface Customer {
  jibPib: string;
  name: string;
  address: string;
  city: string;
  country: string;
}

export interface InvoiceDates {
  issueDate: string;
  bookingDate: string;
  dueDate?: string;
}

export interface Konto {
  code: string;
  name: string;
}

export interface LineItem {
  id?: number;
  konto: Konto;
  description: string;
  amount: number;
  vat: number;
  vatAmount: number;
  total: number;
}

export interface InvoiceTotals {
  subtotal: number;
  vatTotal: number;
  total: number;
}

export interface Invoice {
  id: number;
  uploadId?: string;
  supplier: Supplier;
  customer: Customer;
  dates: InvoiceDates;
  lineItems: LineItem[];
  totals: InvoiceTotals;
  status: 'Draft' | 'Pending' | 'Approved' | 'Rejected' | 'Booked';
  createdAt: string;
  updatedAt?: string;
}
```

## Example Component Usage

### Login Page

```typescript
import { Component } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.page.html',
})
export class LoginPage {
  username: string = '';
  password: string = '';
  errorMessage: string = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  async login() {
    const result = await this.authService.login(this.username, this.password);

    if (result.success) {
      this.router.navigate(['/invoices']);
    } else {
      this.errorMessage = result.error || 'Login failed';
    }
  }
}
```

### Invoice List Page

```typescript
import { Component, OnInit } from '@angular/core';
import { InvoiceService } from '../services/invoice.service';
import { AuthService } from '../services/auth.service';
import { Invoice } from '../models/invoice.models';

@Component({
  selector: 'app-invoice-list',
  templateUrl: './invoice-list.page.html',
})
export class InvoiceListPage implements OnInit {
  invoices: Invoice[] = [];
  page: number = 0;
  size: number = 20;
  total: number = 0;
  loading: boolean = false;

  constructor(
    private invoiceService: InvoiceService,
    private authService: AuthService
  ) {}

  async ngOnInit() {
    await this.loadInvoices();
  }

  async loadInvoices(status?: string) {
    this.loading = true;
    const user = this.authService.getCurrentUser();

    const result = await this.invoiceService.getInvoices(
      user.id,
      this.page,
      this.size,
      status
    );

    this.invoices = result.items;
    this.total = result.total;
    this.loading = false;
  }

  async nextPage() {
    this.page++;
    await this.loadInvoices();
  }

  async previousPage() {
    if (this.page > 0) {
      this.page--;
      await this.loadInvoices();
    }
  }
}
```

### Camera Upload Example

```typescript
import { Component } from '@angular/core';
import { Camera, CameraResultType } from '@capacitor/camera';
import { InvoiceService } from '../services/invoice.service';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-upload-invoice',
  templateUrl: './upload-invoice.page.html',
})
export class UploadInvoicePage {

  constructor(
    private invoiceService: InvoiceService,
    private authService: AuthService,
    private router: Router
  ) {}

  async takePicture() {
    const image = await Camera.getPhoto({
      quality: 90,
      allowEditing: false,
      resultType: CameraResultType.Base64
    });

    const base64Image = image.base64String;

    // Upload image
    const user = this.authService.getCurrentUser();
    const uploadResult = await this.invoiceService.uploadImage(
      user.id,
      base64Image!
    );

    console.log('Upload ID:', uploadResult.uploadId);

    // Parse invoice with OCR
    const parsedInvoice = await this.invoiceService.parseUploadedInvoice(
      uploadResult.uploadId
    );

    // Navigate to invoice creation with pre-filled data
    this.router.navigate(['/create-invoice'], {
      state: { parsedInvoice }
    });
  }
}
```

## Error Handling

```typescript
import { ApolloError } from '@apollo/client';

async function handleGraphQLRequest() {
  try {
    const result = await apolloClient.query({ ... });
    return { success: true, data: result.data };
  } catch (error) {
    if (error instanceof ApolloError) {
      console.error('GraphQL Error:', error.message);
      console.error('Network Error:', error.networkError);
      console.error('GraphQL Errors:', error.graphQLErrors);

      return {
        success: false,
        error: error.message || 'An error occurred'
      };
    }
    throw error;
  }
}
```

## Authentication Guard

Create `src/guards/auth.guard.ts`:

```typescript
import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  canActivate(): boolean {
    if (this.authService.isAuthenticated()) {
      return true;
    } else {
      this.router.navigate(['/login']);
      return false;
    }
  }
}
```

Usage in routing:

```typescript
const routes: Routes = [
  {
    path: 'invoices',
    component: InvoiceListPage,
    canActivate: [AuthGuard]
  }
];
```

## Envirnoment Configuration

`src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/graphql'
};
```

`src/environments/environment.prod.ts`:

```typescript
export const environment = {
  production: true,
  apiUrl: 'https://your-production-api.com/graphql'
};
```

## Testing

Example unit test for AuthService:

```typescript
import { TestBed } from '@angular/core/testing';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(AuthService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should return false for unauthenticated user', () => {
    localStorage.clear();
    expect(service.isAuthenticated()).toBe(false);
  });

  it('should store token on successful login', async () => {
    // Mock successful login
    // Test implementation here
  });
});
```

## Gotovo!

Sada možete koristiti Accounting API iz vaše Ionic aplikacije. 🚀

Za dodatna pitanja, pogledajte:
- Backend README.md
- Backend SETUP_GUIDE.md
- GraphQL Playground: http://localhost:5000/graphql

