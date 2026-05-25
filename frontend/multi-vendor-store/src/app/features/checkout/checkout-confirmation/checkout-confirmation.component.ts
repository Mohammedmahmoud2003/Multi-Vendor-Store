import { CurrencyPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { PlacedOrder } from '../../../core/models/checkout.model';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-checkout-confirmation',
  standalone: true,
  imports: [CurrencyPipe, RouterLink, MatCardModule, MatButtonModule, MatIconModule],
  template: `
    <div class="max-w-2xl mx-auto px-4 py-16 text-center">
      <mat-icon class="!text-6xl text-green-600 mb-4">check_circle</mat-icon>
      <h1 class="text-2xl font-bold text-slate-900">Thank you for your order!</h1>
      <p class="text-slate-600 mt-2">Your order has been placed successfully.</p>

      @if (grandTotal() > 0) {
        <p class="text-xl font-semibold text-brand-700 mt-4">Total: {{ grandTotal() | currency }}</p>
      }

      @if (orders().length > 0) {
        <mat-card class="!rounded-xl border border-slate-200 mt-8 text-left">
          <mat-card-content class="!p-5">
            <h2 class="font-semibold text-slate-900 mb-3">Order numbers</h2>
            <ul class="space-y-2 text-sm">
              @for (o of orders(); track o.id) {
                <li class="flex justify-between items-center gap-4">
                  <span>{{ o.orderNumber }} · {{ o.sellerName }}</span>
                  <span class="flex items-center gap-3">
                    <span class="font-medium">{{ o.totalAmount | currency }}</span>
                    @if (auth.isAuthenticated()) {
                      <a mat-stroked-button [routerLink]="['/orders/track', o.id]" class="!text-xs">Track</a>
                    }
                  </span>
                </li>
              }
            </ul>
          </mat-card-content>
        </mat-card>
      }

      <div class="flex flex-wrap justify-center gap-3 mt-8">
        @if (auth.isAuthenticated()) {
          <a mat-flat-button color="primary" routerLink="/account/orders">View orders</a>
        }
        <a mat-stroked-button routerLink="/products">Continue shopping</a>
      </div>
    </div>
  `
})
export class CheckoutConfirmationComponent {
  private readonly router = inject(Router);
  readonly auth = inject(AuthService);

  readonly orders = signal<PlacedOrder[]>([]);
  readonly grandTotal = signal(0);

  constructor() {
    const nav = this.router.getCurrentNavigation();
    const state = nav?.extras?.state as { orders?: PlacedOrder[]; grandTotal?: number } | undefined;
    if (state?.orders) {
      this.orders.set(state.orders);
      this.grandTotal.set(state.grandTotal ?? 0);
    } else {
      this.router.navigate(['/']);
    }
  }
}
