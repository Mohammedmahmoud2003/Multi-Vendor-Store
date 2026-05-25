import { Routes } from '@angular/router';
import { authGuard, guestGuard, roleGuard } from './guards/auth.guard';
import { MainLayoutComponent } from './layout/main-layout/main-layout.component';

export const routes: Routes = [
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      {
        path: '',
        loadComponent: () => import('./features/home/home.component').then((m) => m.HomeComponent)
      },
      {
        path: 'products',
        loadComponent: () =>
          import('./features/products/product-list/product-list.component').then((m) => m.ProductListComponent)
      },
      {
        path: 'products/:id',
        loadComponent: () =>
          import('./features/products/product-detail/product-detail.component').then((m) => m.ProductDetailComponent)
      },
      {
        path: 'cart',
        loadComponent: () => import('./features/cart/cart.component').then((m) => m.CartComponent)
      },
      {
        path: 'checkout',
        loadComponent: () =>
          import('./features/checkout/checkout.component').then((m) => m.CheckoutComponent)
      },
      {
        path: 'checkout/payment',
        loadComponent: () =>
          import('./features/checkout/payment/payment.component').then((m) => m.PaymentComponent)
      },
      {
        path: 'checkout/payment/success',
        loadComponent: () =>
          import('./features/checkout/payment-success/payment-success.component').then(
            (m) => m.PaymentSuccessComponent
          )
      },
      {
        path: 'checkout/confirmation',
        loadComponent: () =>
          import('./features/checkout/checkout-confirmation/checkout-confirmation.component').then(
            (m) => m.CheckoutConfirmationComponent
          )
      },
      {
        path: 'orders/track/:id',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/orders/order-tracking/order-tracking.component').then(
            (m) => m.OrderTrackingComponent
          )
      },
      {
        path: 'vendor',
        canActivate: [roleGuard(['Seller', 'Vendor'])],
        loadComponent: () =>
          import('./features/vendor/vendor-layout/vendor-layout.component').then((m) => m.VendorLayoutComponent),
        children: [
          { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
          {
            path: 'dashboard',
            loadComponent: () =>
              import('./features/vendor/vendor-dashboard/vendor-dashboard.component').then((m) => m.VendorDashboardComponent)
          },
          {
            path: 'products',
            children: [
              {
                path: '',
                loadComponent: () =>
                  import('./features/vendor/vendor-products/vendor-products.component').then((m) => m.VendorProductsComponent)
              },
              {
                path: 'new',
                loadComponent: () =>
                  import('./features/vendor/vendor-product-form/vendor-product-form.component').then(
                    (m) => m.VendorProductFormComponent
                  )
              },
              {
                path: ':id/edit',
                loadComponent: () =>
                  import('./features/vendor/vendor-product-form/vendor-product-form.component').then(
                    (m) => m.VendorProductFormComponent
                  )
              }
            ]
          },
          {
            path: 'inventory',
            loadComponent: () =>
              import('./features/vendor/vendor-inventory/vendor-inventory.component').then((m) => m.VendorInventoryComponent)
          },
          {
            path: 'orders',
            loadComponent: () =>
              import('./features/vendor/vendor-orders/vendor-orders.component').then((m) => m.VendorOrdersComponent)
          },
          {
            path: 'earnings',
            loadComponent: () =>
              import('./features/vendor/vendor-earnings/vendor-earnings.component').then((m) => m.VendorEarningsComponent)
          },
          {
            path: 'payouts',
            loadComponent: () =>
              import('./features/vendor/vendor-payouts/vendor-payouts.component').then((m) => m.VendorPayoutsComponent)
          },
          {
            path: 'reports',
            loadComponent: () =>
              import('./features/vendor/vendor-reports/vendor-reports.component').then((m) => m.VendorReportsComponent)
          }
        ]
      },
      {
        path: 'admin',
        canActivate: [roleGuard(['Admin'])],
        loadComponent: () =>
          import('./features/admin/admin-layout/admin-layout.component').then((m) => m.AdminLayoutComponent),
        children: [
          { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
          {
            path: 'dashboard',
            loadComponent: () =>
              import('./features/admin/admin-dashboard/admin-dashboard.component').then(
                (m) => m.AdminDashboardComponent
              )
          },
          {
            path: 'users',
            loadComponent: () =>
              import('./features/admin/admin-users/admin-users.component').then((m) => m.AdminUsersComponent)
          },
          {
            path: 'products',
            children: [
              {
                path: '',
                loadComponent: () =>
                  import('./features/vendor/vendor-products/vendor-products.component').then(
                    (m) => m.VendorProductsComponent
                  )
              },
              {
                path: 'new',
                loadComponent: () =>
                  import('./features/vendor/vendor-product-form/vendor-product-form.component').then(
                    (m) => m.VendorProductFormComponent
                  )
              },
              {
                path: ':id/edit',
                loadComponent: () =>
                  import('./features/vendor/vendor-product-form/vendor-product-form.component').then(
                    (m) => m.VendorProductFormComponent
                  )
              }
            ]
          },
          {
            path: 'categories',
            loadComponent: () =>
              import('./features/admin/admin-categories/admin-categories.component').then(
                (m) => m.AdminCategoriesComponent
              )
          },
          {
            path: 'orders',
            loadComponent: () =>
              import('./features/admin/admin-orders/admin-orders.component').then((m) => m.AdminOrdersComponent)
          },
          {
            path: 'coupons',
            loadComponent: () =>
              import('./features/admin/admin-coupons/admin-coupons.component').then((m) => m.AdminCouponsComponent)
          },
          {
            path: 'banners',
            loadComponent: () =>
              import('./features/admin/admin-banners/admin-banners.component').then((m) => m.AdminBannersComponent)
          }
        ]
      },
      {
        path: 'account',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/account/account-layout/account-layout.component').then((m) => m.AccountLayoutComponent),
        children: [
          { path: '', redirectTo: 'profile', pathMatch: 'full' },
          {
            path: 'profile',
            loadComponent: () =>
              import('./features/account/profile/profile.component').then((m) => m.ProfileComponent)
          },
          {
            path: 'addresses',
            loadComponent: () =>
              import('./features/account/addresses/addresses.component').then((m) => m.AddressesComponent)
          },
          {
            path: 'wishlist',
            loadComponent: () =>
              import('./features/account/wishlist/wishlist.component').then((m) => m.WishlistComponent)
          },
          {
            path: 'favorites',
            loadComponent: () =>
              import('./features/account/favorites/favorites.component').then((m) => m.FavoritesComponent)
          },
          {
            path: 'orders',
            loadComponent: () =>
              import('./features/account/orders/orders.component').then((m) => m.OrdersComponent)
          },
          {
            path: 'payments',
            loadComponent: () =>
              import('./features/account/payments/payments.component').then((m) => m.PaymentsComponent)
          },
          {
            path: 'reviews',
            loadComponent: () =>
              import('./features/account/reviews/reviews.component').then((m) => m.ReviewsComponent)
          }
        ]
      }
    ]
  },
  {
    path: 'auth',
    component: MainLayoutComponent,
    children: [
      {
        path: 'login',
        canActivate: [guestGuard],
        loadComponent: () => import('./features/auth/login/login.component').then((m) => m.LoginComponent)
      },
      {
        path: 'register',
        canActivate: [guestGuard],
        loadComponent: () => import('./features/auth/register/register.component').then((m) => m.RegisterComponent)
      },
      {
        path: 'forgot-password',
        canActivate: [guestGuard],
        loadComponent: () =>
          import('./features/auth/forgot-password/forgot-password.component').then((m) => m.ForgotPasswordComponent)
      },
      {
        path: 'reset-password',
        canActivate: [guestGuard],
        loadComponent: () =>
          import('./features/auth/reset-password/reset-password.component').then((m) => m.ResetPasswordComponent)
      },
      {
        path: 'confirm-email',
        loadComponent: () =>
          import('./features/auth/confirm-email/confirm-email.component').then((m) => m.ConfirmEmailComponent)
      }
    ]
  },
  { path: '**', redirectTo: '' }
];
