import { CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Cart, CartItem } from '../../core/models/cart.model';
import { CheckoutPreview } from '../../core/models/checkout.model';
import { resolveAssetUrl } from '../../core/utils/asset-url';
import { AuthService } from '../../services/auth.service';
import { CartService } from '../../services/cart.service';
import { CartStateService } from '../../services/cart-state.service';
import { CheckoutService } from '../../services/checkout.service';
import { CouponService } from '../../services/coupon.service';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { OrderSummaryComponent } from '../../shared/components/order-summary/order-summary.component';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [
    CurrencyPipe,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    EmptyStateComponent,
    LoadingSpinnerComponent,
    OrderSummaryComponent
  ],
  templateUrl: './cart.component.html',
  styleUrl: './cart.component.scss'
})
export class CartComponent implements OnInit {
  readonly auth = inject(AuthService);
  readonly cartState = inject(CartStateService);
  private readonly cartApi = inject(CartService);
  private readonly checkoutService = inject(CheckoutService);
  private readonly couponService = inject(CouponService);
  private readonly snackBar = inject(MatSnackBar);

  readonly loading = signal(true);
  readonly cart = signal<Cart | null>(null);
  readonly preview = signal<CheckoutPreview | null>(null);
  readonly couponCode = signal('');
  readonly applyingCoupon = signal(false);

  ngOnInit(): void {
    if (this.auth.isAuthenticated()) {
      this.loadAuthCart();
    } else {
      this.loadGuestPreview();
    }
  }

  imageUrl(url?: string | null): string | null {
    return resolveAssetUrl(url);
  }

  updateQty(item: CartItem, qty: number): void {
    if (qty < 1) {
      return;
    }
    this.cartApi.updateQuantity(item.productId, qty).subscribe({
      next: () => this.loadAuthCart(),
      error: (err) => this.snackBar.open(err?.message ?? 'Update failed', 'Close', { duration: 4000 })
    });
  }

  remove(item: CartItem): void {
    this.cartApi.removeItem(item.productId).subscribe({
      next: () => {
        this.cartState.refreshCount();
        this.loadAuthCart();
      }
    });
  }

  removeGuest(productId: string): void {
    this.cartState.removeGuestItem(productId);
    this.loadGuestPreview();
  }

  updateGuestQty(productId: string, qty: number): void {
    if (qty < 1) {
      this.cartState.removeGuestItem(productId);
    } else {
      this.cartState.updateGuestQuantity(productId, qty);
    }
    this.loadGuestPreview();
  }

  applyCoupon(): void {
    const code = this.couponCode().trim();
    if (!code) {
      return;
    }
    this.applyingCoupon.set(true);
    const subTotal = this.auth.isAuthenticated()
      ? (this.cart()?.subTotal ?? 0)
      : this.cartState.subTotal();

    this.couponService.validate({ code, subTotal }).subscribe({
      next: (result) => {
        this.applyingCoupon.set(false);
        if (!result.isValid) {
          this.snackBar.open(result.message, 'Close', { duration: 4000 });
          return;
        }
        this.snackBar.open(result.message, 'Close', { duration: 3000 });
        this.refreshPreview(code);
      },
      error: () => this.applyingCoupon.set(false)
    });
  }

  private loadAuthCart(): void {
    this.loading.set(true);
    this.cartApi.getCart().subscribe({
      next: (c) => {
        this.cart.set(c);
        this.cartState.cart.set(c);
        this.loading.set(false);
        if (c.items.length > 0) {
          this.refreshPreview(this.couponCode() || undefined);
        } else {
          this.preview.set(null);
        }
      },
      error: () => this.loading.set(false)
    });
  }

  private loadGuestPreview(): void {
    this.loading.set(false);
    const items = this.cartState.guestItemsForCheckout();
    if (items.length === 0) {
      this.preview.set(null);
      return;
    }
    this.refreshPreview(this.couponCode() || undefined);
  }

  private refreshPreview(couponCode?: string): void {
    const request = this.auth.isAuthenticated()
      ? { couponCode: couponCode ?? null }
      : { couponCode: couponCode ?? null, items: this.cartState.guestItemsForCheckout() };

    const call = this.auth.isAuthenticated()
      ? this.checkoutService.preview(request)
      : this.checkoutService.previewGuest(request);

    call.subscribe({
      next: (p) => this.preview.set(p),
      error: () => this.preview.set(null)
    });
  }
}
