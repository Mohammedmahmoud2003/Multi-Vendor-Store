import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';

@Component({
  selector: 'app-account-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, MatListModule, MatIconModule],
  template: `
    <div class="max-w-7xl mx-auto w-full px-4 py-6 md:py-8 overflow-x-hidden">
      <h1 class="text-2xl md:text-3xl font-bold text-slate-900 mb-4 md:mb-6">My Account</h1>
      <div class="flex flex-col lg:flex-row gap-6">
        <nav class="w-full lg:w-64 shrink-0">
          <mat-nav-list class="!bg-white rounded-xl border border-slate-200 shadow-sm !p-2">
            @for (item of navItems; track item.path) {
              <a
                mat-list-item
                [routerLink]="item.path"
                routerLinkActive="!bg-brand-50 !text-brand-700"
                class="!rounded-lg"
              >
                <mat-icon matListItemIcon>{{ item.icon }}</mat-icon>
                <span matListItemTitle>{{ item.label }}</span>
              </a>
            }
          </mat-nav-list>
        </nav>
        <main class="flex-1 min-w-0">
          <router-outlet />
        </main>
      </div>
    </div>
  `
})
export class AccountLayoutComponent {
  readonly navItems = [
    { path: '/account/profile', label: 'Profile', icon: 'person' },
    { path: '/account/addresses', label: 'Addresses', icon: 'location_on' },
    { path: '/account/wishlist', label: 'Wishlist', icon: 'favorite_border' },
    { path: '/account/favorites', label: 'Favorites', icon: 'favorite' },
    { path: '/account/orders', label: 'Order History', icon: 'receipt_long' },
    { path: '/account/payments', label: 'Payments', icon: 'payments' },
    { path: '/account/reviews', label: 'Reviews', icon: 'rate_review' }
  ];
}
