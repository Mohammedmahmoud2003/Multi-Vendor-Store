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
  selector: 'app-admin-layout',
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
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.scss'
})
export class AdminLayoutComponent {
  readonly auth = inject(AuthService);
  readonly sidenavOpen = signal(true);
  readonly isMobile = signal(window.innerWidth < 1024);

  readonly navItems: NavItem[] = [
    { path: '/admin/dashboard', label: 'Dashboard', icon: 'dashboard' },
    { path: '/admin/users', label: 'Users', icon: 'group' },
    { path: '/admin/products', label: 'Products', icon: 'inventory_2' },
    { path: '/admin/categories', label: 'Categories', icon: 'category' },
    { path: '/admin/orders', label: 'Orders', icon: 'receipt_long' },
    { path: '/admin/coupons', label: 'Promo codes', icon: 'local_offer' },
    { path: '/admin/banners', label: 'Banners', icon: 'view_carousel' }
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
