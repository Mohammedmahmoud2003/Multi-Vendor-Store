import { Injectable, computed, inject, signal } from '@angular/core';
import { catchError, of, tap } from 'rxjs';
import { Cart, GuestCartLine } from '../core/models/cart.model';
import { AuthService } from './auth.service';
import { CartService } from './cart.service';

const GUEST_CART_KEY = 'marketplace_guest_cart';

@Injectable({ providedIn: 'root' })
export class CartStateService {
  private readonly auth = inject(AuthService);
  private readonly cartApi = inject(CartService);

  readonly cart = signal<Cart | null>(null);
  readonly guestLines = signal<GuestCartLine[]>(this.loadGuestCart());
  readonly loading = signal(false);

  readonly itemCount = computed(() => {
    if (this.auth.isAuthenticated()) {
      return this.cart()?.itemCount ?? 0;
    }
    return this.guestLines().reduce((sum, l) => sum + l.quantity, 0);
  });

  readonly subTotal = computed(() => {
    if (this.auth.isAuthenticated()) {
      return this.cart()?.subTotal ?? 0;
    }
    return this.guestLines().reduce((sum, l) => sum + (l.unitPrice ?? 0) * l.quantity, 0);
  });

  refresh(): void {
    if (this.auth.isAuthenticated()) {
      this.loading.set(true);
      this.cartApi
        .getCart()
        .pipe(
          tap((c) => {
            this.cart.set(c);
            this.loading.set(false);
          }),
          catchError(() => {
            this.loading.set(false);
            return of(null);
          })
        )
        .subscribe();
    } else {
      this.guestLines.set(this.loadGuestCart());
    }
  }

  refreshCount(): void {
    if (this.auth.isAuthenticated()) {
      this.cartApi
        .getCount()
        .pipe(
          tap(({ count }) => {
            const current = this.cart();
            if (current) {
              this.cart.set({ ...current, itemCount: count });
            } else {
              this.refresh();
            }
          }),
          catchError(() => of(null))
        )
        .subscribe();
    }
  }

  addToCart(
    productId: string,
    quantity: number,
    meta?: { name: string; price: number; imageUrl?: string | null }
  ): void {
    if (this.auth.isAuthenticated()) {
      this.cartApi.addItem(productId, quantity).subscribe({
        next: () => this.refresh()
      });
      return;
    }

    const lines = [...this.guestLines()];
    const existing = lines.find((l) => l.productId === productId);
    if (existing) {
      existing.quantity += quantity;
    } else {
      lines.push({
        productId,
        quantity,
        productName: meta?.name,
        unitPrice: meta?.price,
        primaryImageUrl: meta?.imageUrl
      });
    }
    this.saveGuestCart(lines);
  }

  updateGuestQuantity(productId: string, quantity: number): void {
    const lines = this.guestLines()
      .map((l) => (l.productId === productId ? { ...l, quantity } : l))
      .filter((l) => l.quantity > 0);
    this.saveGuestCart(lines);
  }

  removeGuestItem(productId: string): void {
    this.saveGuestCart(this.guestLines().filter((l) => l.productId !== productId));
  }

  clearGuestCart(): void {
    this.saveGuestCart([]);
  }

  mergeGuestCartOnLogin(): void {
    const guest = this.loadGuestCart();
    if (guest.length === 0) {
      return;
    }
    this.cartApi
      .mergeGuestCart(guest.map((l) => ({ productId: l.productId, quantity: l.quantity })))
      .subscribe({
        next: () => {
          localStorage.removeItem(GUEST_CART_KEY);
          this.guestLines.set([]);
          this.refresh();
        }
      });
  }

  guestItemsForCheckout(): { productId: string; quantity: number }[] {
    return this.guestLines().map((l) => ({ productId: l.productId, quantity: l.quantity }));
  }

  private saveGuestCart(lines: GuestCartLine[]): void {
    localStorage.setItem(GUEST_CART_KEY, JSON.stringify(lines));
    this.guestLines.set(lines);
  }

  private loadGuestCart(): GuestCartLine[] {
    try {
      const raw = localStorage.getItem(GUEST_CART_KEY);
      return raw ? (JSON.parse(raw) as GuestCartLine[]) : [];
    } catch {
      return [];
    }
  }
}
