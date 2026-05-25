import { Component, HostListener, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { AuthService } from '../../../services/auth.service';

interface NavItem {
  path: string;
  label: string;
  icon: string;
}

@Component({
  selector: 'app-vendor-layout',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatSidenavModule,
    MatToolbarModule,
    MatListModule,
    MatIconModule,
    MatButtonModule
  ],
  templateUrl: './vendor-layout.component.html',
  styleUrl: './vendor-layout.component.scss'
})
export class VendorLayoutComponent {
  readonly auth = inject(AuthService);
  readonly sidenavOpen = signal(true);
  readonly isMobile = signal(window.innerWidth < 1024);

  readonly navItems: NavItem[] = [
    { path: '/vendor/dashboard', label: 'Dashboard', icon: 'dashboard' },
    { path: '/vendor/products', label: 'Products', icon: 'inventory_2' },
    { path: '/vendor/inventory', label: 'Inventory', icon: 'inventory' },
    { path: '/vendor/orders', label: 'Orders', icon: 'receipt_long' },
    { path: '/vendor/earnings', label: 'Earnings', icon: 'trending_up' },
    { path: '/vendor/payouts', label: 'Payouts', icon: 'account_balance_wallet' },
    { path: '/vendor/reports', label: 'Reports', icon: 'bar_chart' }
  ];

  toggleSidenav(): void {
    this.sidenavOpen.update((v) => !v);
  }

  closeSidenav(): void {
    if (this.isMobile()) {
      this.sidenavOpen.set(false);
    }
  }

  drawerMode(): 'side' | 'over' {
    return this.isMobile() ? 'over' : 'side';
  }

  drawerOpened(): boolean {
    return this.isMobile() ? this.sidenavOpen() : true;
  }

  @HostListener('window:resize')
  onResize(): void {
    const mobile = window.innerWidth < 1024;
    this.isMobile.set(mobile);
    if (!mobile) {
      this.sidenavOpen.set(true);
    }
  }
}
