# Multi-Vendor eCommerce Platform

Full-stack multi-vendor marketplace with **ASP.NET Core 8** (Clean Architecture) and **Angular 19** (standalone components, Material, Tailwind).

## Solution structure

```
Anguler Project/
├── backend/
│   ├── MultiVendorECommerce.sln
│   └── src/
│       ├── Domain/           # Entities, enums, repository contracts
│       ├── Application/    # DTOs, services, validators, AutoMapper
│       ├── Persistence/    # EF Core, DbContext, repositories, UoW
│       ├── Infrastructure/ # JWT, Identity, auth implementation
│       └── API/              # Controllers, middleware, Swagger, Serilog
└── frontend/
    └── multi-vendor-store/
        └── src/app/
            ├── core/         # Models, constants
            ├── shared/       # Reusable UI components
            ├── features/     # Home, products, auth, vendor, cart
            ├── layout/       # Header, footer, main layout
            ├── guards/       # Auth & role guards
            ├── interceptors/ # JWT + error handling
            └── services/     # API, auth, product services
```

## Backend features

- Clean Architecture (Domain → Application → Persistence → Infrastructure → API)
- Generic repository + Unit of Work
- SQL Server + EF Core migrations
- JWT authentication + ASP.NET Identity (Admin, Seller, Customer)
- Full SQL Server schema: Users, Roles, Sellers, Products, Categories, Reviews, Orders, Cart, Wishlist, Payments, Coupons, Notifications
- AutoMapper, FluentValidation, global exception middleware
- Wrapped `ApiResponse<T>` for all API results
- Swagger UI, CORS, Serilog (console + file)

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) or LocalDB (default connection string)
- [Node.js 20+](https://nodejs.org/)

## Run the API

```bash
cd backend
dotnet ef database update --project src/Persistence --startup-project src/API
dotnet run --project src/API --launch-profile https
```

- Swagger: https://localhost:7061
- API base: https://localhost:7061/api

Update `ConnectionStrings:DefaultConnection` in `src/API/appsettings.json` for your SQL Server instance.

### Database schema

| Resource | Path |
|----------|------|
| ERD & design notes | `backend/database/docs/DATABASE_ERD.md` |
| Idempotent SQL script | `backend/database/scripts/001_CompleteSchema.sql` |
| EF migration | `backend/src/Persistence/Migrations/` |
| C# seeders | `backend/src/Persistence/Seeders/` |

Demo accounts (seeded on startup): `admin@marketplace.local`, `customer@marketplace.local`, `seller@marketplace.local` (see ERD doc for passwords).

## Run the Angular app

```bash
cd frontend/multi-vendor-store
npm install
npm start
```

- App: http://localhost:4200
- API URL is configured in `src/environments/environment.development.ts`

## Payment APIs (Stripe & PayPal)

| Feature | Endpoints |
|---------|-----------|
| Public config | `GET /api/payments/config` (publishable keys only) |
| Payment history | `GET /api/payments/my`, `GET /api/payments/{id}` |
| Stripe Payment Intent | `POST /api/payments/stripe/payment-intent` |
| Stripe Checkout | `POST /api/payments/stripe/checkout-session` |
| Confirm Stripe | `POST /api/payments/stripe/confirm` |
| PayPal | `POST /api/payments/paypal/create-order`, `POST /api/payments/paypal/capture` |
| Refund (Admin) | `POST /api/payments/{id}/refund` |
| Webhooks | `POST /api/webhooks/payments/stripe`, `POST /api/webhooks/payments/paypal` |

Configure keys in `src/API/appsettings.json` under `Payments`. With empty keys, `UseMockPayments: true` enables demo checkout without live charges.

**Security:** Secret keys stay server-side; Stripe webhooks verify signatures; amounts are validated against pending checkout groups before capture.

## Cart & checkout APIs

| Feature | Endpoints |
|---------|-----------|
| Cart (auth) | `GET /api/cart`, `POST /api/cart/items`, `PUT /api/cart/items/{productId}`, `DELETE /api/cart/items/{productId}`, `POST /api/cart/merge` |
| Checkout preview | `POST /api/checkout/preview` (auth), `POST /api/checkout/preview/guest` (anonymous + items) |
| Place order | `POST /api/checkout` (auth), `POST /api/checkout/guest` (anonymous) |
| Coupons | `POST /api/coupons/validate` |

Demo promo codes: `WELCOME10`, `FLAT25`, `FREESHIP` (free shipping).

Tax/shipping rates: `Checkout` section in `appsettings.json`.

## Angular storefront

- `/cart` — cart (guest uses localStorage; signed-in uses API)
- `/checkout` — shipping, payment, order summary
- `/checkout/payment` — Stripe Elements / PayPal / demo payment
- `/checkout/payment/success` — return URL handler
- `/checkout/confirmation` — order placed
- `/account/payments` — payment history

## User management APIs (JWT required unless noted)

| Feature | Endpoints |
|---------|-----------|
| Profile | `GET/PUT /api/users/profile`, `POST /api/users/profile/image` (multipart) |
| Addresses | `GET/POST /api/addresses`, `PUT/DELETE /api/addresses/{id}`, `POST /api/addresses/{id}/default` |
| Wishlist | `GET /api/wishlist`, `POST/DELETE /api/wishlist/{productId}` |
| Favorites | `GET /api/favorites`, `POST/DELETE /api/favorites/{productId}` |
| Orders | `GET /api/orders/my`, `GET /api/orders/{id}` |
| Reviews | `GET /api/reviews/product/{productId}` (anonymous), `GET/POST/PUT/DELETE /api/reviews/...` |

Profile images are stored under `wwwroot/uploads` and served at `/uploads/...`.

## Angular account area

After login, open **Account** from the header menu:

- `/account/profile` — edit name, upload profile photo
- `/account/addresses` — CRUD shipping/billing addresses
- `/account/wishlist` — saved products
- `/account/favorites` — favorite products
- `/account/orders` — order history with expandable details
- `/account/reviews` — manage your reviews

## Product management APIs

| Area | Endpoints |
|------|-----------|
| Catalog (public) | `GET /api/products` — search, filters (`categoryId`, `minPrice`, `maxPrice`, `minRating`, `inStockOnly`, `isFeatured`), sort (`name`, `price`, `rating`, `createdAt`) |
| Product detail | `GET /api/products/{id}` — images, specifications, ratings |
| Categories | `GET /api/categories/tree`, `GET /api/categories` |
| Seller | `GET /api/products/my`, `POST/PUT/DELETE /api/products`, `POST /api/products/{id}/images` |
| Admin | `GET /api/products/admin/all`, category CRUD `POST/PUT/DELETE /api/categories` |

Run migration for product specifications: `dotnet ef database update` (includes `AddProductSpecifications`).

## Angular product UI

- `/products` — filters sidebar, pagination, sorting
- `/products/:id` — gallery, specs table, reviews
- `/vendor/products` — seller product list and CRUD form
- `/admin/categories` — category/subcategory management
- `/admin/products` — admin view of all products

## Quick API test

1. `POST /api/auth/register` — register as Customer or Vendor
2. `POST /api/auth/login` — obtain JWT
3. `GET /api/products` — list products (anonymous)
4. `POST /api/products` — create product (Vendor role + Bearer token)
5. `GET /api/users/profile` — view profile (Bearer token)

## Default roles

| Role     | Description                          |
|----------|--------------------------------------|
| Admin    | Platform administration              |
| Seller   | Store owner (requires approval flag) |
| Customer | Shopper with cart                    |

## Security note

Change `JwtSettings:Secret` in production and never commit real secrets to source control.
