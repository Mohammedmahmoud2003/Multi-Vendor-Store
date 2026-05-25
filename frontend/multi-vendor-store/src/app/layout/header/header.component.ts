import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { MatBadgeModule } from '@angular/material/badge';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatToolbarModule } from '@angular/material/toolbar';
import { Subject, takeUntil } from 'rxjs';
import { AuthService } from '../../services/auth.service';
import { CartStateService } from '../../services/cart-state.service';
import { NotificationService } from '../../services/notification.service';
import { OrderHubService } from '../../services/order-hub.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [
    RouterLink,
    RouterLinkActive,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatMenuModule,
    MatBadgeModule
  ],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent implements OnInit, OnDestroy {
  readonly auth = inject(AuthService);
  readonly cartState = inject(CartStateService);
  private readonly router = inject(Router);
  private readonly notifications = inject(NotificationService);
  private readonly orderHub = inject(OrderHubService);
  private readonly destroy$ = new Subject<void>();

  readonly unreadCount = signal(0);
  readonly currentUrl = signal(this.router.url);
  readonly publicNavItems = [
    { path: '/', label: 'Home' },
    { path: '/products', label: 'Products' }
  ];
  readonly vendorNavItems = [
    { path: '/vendor/dashboard', label: 'Dashboard' },
    { path: '/vendor/products', label: 'Products' },
    { path: '/vendor/inventory', label: 'Inventory' },
    { path: '/vendor/orders', label: 'Orders' },
    { path: '/vendor/earnings', label: 'Earnings' },
    { path: '/vendor/payouts', label: 'Payouts' },
    { path: '/vendor/reports', label: 'Reports' }
  ];
  readonly adminNavItems = [
    { path: '/admin/dashboard', label: 'Dashboard' },
    { path: '/admin/users', label: 'Users' },
    { path: '/admin/products', label: 'Products' },
    { path: '/admin/categories', label: 'Categories' },
    { path: '/admin/orders', label: 'Orders' },
    { path: '/admin/coupons', label: 'Promo codes' },
    { path: '/admin/banners', label: 'Banners' }
  ];

  get isVendorPanel(): boolean {
    return this.currentUrl().startsWith('/vendor');
  }

  get isAdminPanel(): boolean {
    return this.currentUrl().startsWith('/admin');
  }

  get isPublicNav(): boolean {
    return !this.isVendorPanel && !this.isAdminPanel;
  }

  ngOnInit(): void {
    this.cartState.refresh();
    this.currentUrl.set(this.router.url);
    this.router.events.pipe(takeUntil(this.destroy$)).subscribe((event) => {
      if (event instanceof NavigationEnd) {
        this.currentUrl.set(event.urlAfterRedirects);
      }
    });

    if (this.auth.isAuthenticated()) {
      this.refreshUnreadCount();
      void this.orderHub.connect();
      this.orderHub.orderUpdates$.pipe(takeUntil(this.destroy$)).subscribe(() => {
        this.refreshUnreadCount();
      });
    }
  }

  refreshUnreadCount(): void {
    this.notifications.getUnreadCount().subscribe({
      next: (res) => this.unreadCount.set(res.count)
    });
  }

  markAllRead(): void {
    this.notifications.markAllAsRead().subscribe({
      next: () => this.unreadCount.set(0)
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
