# Multi-Vendor eCommerce — Database ERD

## Design principles

| Principle | Implementation |
|-----------|----------------|
| **Normalization** | 3NF — no repeating groups; lookup tables for roles; line items separated from orders |
| **Referential integrity** | FK constraints with explicit `ON DELETE` (Restrict / Cascade / SetNull) |
| **Soft delete** | `IsDeleted`, `DeletedAt` on all `BaseEntity` tables + `Users` |
| **Audit trail** | `CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy` on auditable entities |
| **Multi-vendor** | Orders scoped per **Seller**; products owned by one seller |
| **Security** | ASP.NET Identity: `Users`, `Roles`, `UserRoles`, claims, tokens |

## Entity relationship diagram

```mermaid
erDiagram
    Users ||--o| Sellers : "owns"
    Users ||--o| Carts : "has"
    Users ||--o{ Addresses : "has"
    Users ||--o{ Orders : "places"
    Users ||--o{ Reviews : "writes"
    Users ||--o{ WishlistItems : "saves"
    Users ||--o{ Notifications : "receives"
    Users }o--o{ Roles : "UserRoles"

    Sellers ||--o{ Products : "lists"
    Sellers ||--o{ Orders : "fulfills"
    Sellers ||--o{ Coupons : "optional"

    Categories ||--o{ Products : "classifies"
    Categories ||--o{ Categories : "parent"

    Products ||--o{ ProductImages : "has"
    Products ||--o{ Reviews : "receives"
    Products ||--o{ CartItems : "in"
    Products ||--o{ OrderItems : "in"
    Products ||--o{ WishlistItems : "in"

    Carts ||--o{ CartItems : "contains"

    Orders ||--o{ OrderItems : "contains"
    Orders ||--o{ Payments : "paid_by"
    Orders ||--o{ Reviews : "verified"
    Orders }o--o| Coupons : "applies"
    Orders }o--o| Addresses : "ships_to"

    Users {
        uniqueidentifier Id PK
        string Email
        string FirstName
        string LastName
        bool IsDeleted
        datetime DeletedAt
    }

    Roles {
        uniqueidentifier Id PK
        string Name
    }

    Sellers {
        uniqueidentifier Id PK
        uniqueidentifier UserId FK
        string StoreName
        string Slug UK
        bool IsApproved
    }

    Products {
        uniqueidentifier Id PK
        uniqueidentifier SellerId FK
        uniqueidentifier CategoryId FK
        string Sku
        decimal Price
        bool IsDeleted
    }

    Orders {
        uniqueidentifier Id PK
        string OrderNumber UK
        uniqueidentifier CustomerId FK
        uniqueidentifier SellerId FK
        uniqueidentifier CouponId FK
        int Status
        decimal TotalAmount
    }

    Payments {
        uniqueidentifier Id PK
        uniqueidentifier OrderId FK
        string PaymentReference UK
        decimal Amount
        int Method
        int Status
    }

    Coupons {
        uniqueidentifier Id PK
        string Code UK
        int DiscountType
        decimal DiscountValue
        datetime ValidFrom
        datetime ValidTo
    }

    WishlistItems {
        uniqueidentifier Id PK
        uniqueidentifier UserId FK
        uniqueidentifier ProductId FK
    }

    Notifications {
        uniqueidentifier Id PK
        uniqueidentifier UserId FK
        string Title
        bool IsRead
    }
```

## Table inventory

### Identity & access
| Table | Purpose |
|-------|---------|
| `Users` | Customer, seller, admin accounts (`ApplicationUser`) |
| `Roles` | Admin, Seller, Customer |
| `UserRoles` | Many-to-many user ↔ role |
| `UserClaims`, `UserLogins`, `UserTokens`, `RoleClaims` | Identity provider support |

### Catalog
| Table | Purpose |
|-------|---------|
| `Sellers` | Vendor storefront profile (1:1 with seller user) |
| `Categories` | Hierarchical product taxonomy |
| `Products` | Sellable items per seller |
| `ProductImages` | Gallery images per product |
| `Reviews` | Ratings & comments (optional order link) |

### Commerce
| Table | Purpose |
|-------|---------|
| `Carts` | One cart per customer |
| `CartItems` | Line items in cart |
| `WishlistItems` | Saved products (unique per user+product) |
| `Orders` | Per-seller checkout (multi-vendor = multiple orders) |
| `OrderItems` | Snapshot of product price/SKU at purchase |
| `Payments` | Payment attempts/transactions per order |
| `Coupons` | Platform or seller-specific discounts |
| `Addresses` | Shipping/billing addresses |
| `Notifications` | In-app user notifications |

## Key relationships

1. **User → Seller (1:0..1)** — Only seller-role users have a `Sellers` row.
2. **Seller → Product (1:N)** — Each product belongs to exactly one seller.
3. **Order → Seller + Customer (N:1)** — Multi-vendor: one order per seller per checkout wave.
4. **Order → Payment (1:N)** — Retries/refunds as separate payment rows.
5. **Order → Coupon (N:1)** — Optional; `DiscountAmount` denormalized on order.
6. **WishlistItem** — Junction with unique `(UserId, ProductId)`.

## Soft delete behavior

- Global query filter: `IsDeleted = 0` on all `ISoftDeletable` entities.
- `SaveChanges` converts `Deleted` → `Modified` + sets `IsDeleted = true`, `DeletedAt = UTC now`.
- Child rows (e.g. `OrderItems`) use hard cascade from parent order; products use **Restrict** to preserve history.

## Indexes (high-value)

- `Products(SellerId, IsActive)`, `Products(Sku)`, `Products(Slug)`
- `Orders(OrderNumber)` unique, `Orders(CustomerId, Status)`
- `Coupons(Code)` unique, `Payments(PaymentReference)` unique
- `WishlistItems(UserId, ProductId)` unique
- `Notifications(UserId, IsRead)`
- `IsDeleted` on all soft-deletable tables

## Seed data (development)

| Type | Examples |
|------|----------|
| Roles | Admin, Seller, Customer |
| Users | admin@, customer@, seller@marketplace.local |
| Categories | Electronics (+ Smartphones), Fashion, Home, Sports |
| Coupons | WELCOME10, FLAT25, FREESHIP |
| Products | 3 sample products with images for Tech Hub Store |

Run: `dotnet ef database update` then start API (auto-seed via `DatabaseSeeder`).

## Apply schema

```bash
# EF migration (recommended)
dotnet ef database update --project src/Persistence --startup-project src/API

# Or raw SQL (idempotent)
# Execute database/scripts/001_CompleteSchema.sql against SQL Server
```
