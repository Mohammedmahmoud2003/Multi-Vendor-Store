import { CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatRadioModule } from '@angular/material/radio';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatStepperModule } from '@angular/material/stepper';
import { CheckoutPreview, CheckoutResult } from '../../core/models/checkout.model';
import { Address } from '../../core/models/address.model';
import { AuthService } from '../../services/auth.service';
import { AddressService } from '../../services/address.service';
import { CartStateService } from '../../services/cart-state.service';
import { CheckoutService } from '../../services/checkout.service';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { OrderSummaryComponent } from '../../shared/components/order-summary/order-summary.component';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [
    CurrencyPipe,
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatRadioModule,
    MatSelectModule,
    MatStepperModule,
    LoadingSpinnerComponent,
    OrderSummaryComponent
  ],
  templateUrl: './checkout.component.html',
  styleUrl: './checkout.component.scss'
})
export class CheckoutComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  readonly auth = inject(AuthService);
  private readonly addressService = inject(AddressService);
  private readonly checkoutService = inject(CheckoutService);
  private readonly cartState = inject(CartStateService);

  readonly loading = signal(true);
  readonly placing = signal(false);
  readonly preview = signal<CheckoutPreview | null>(null);
  readonly addresses = signal<Address[]>([]);
  readonly isGuest = signal(false);

  readonly guestForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    street: ['', Validators.required],
    street2: [''],
    city: ['', Validators.required],
    state: ['', Validators.required],
    country: ['USA', Validators.required],
    postalCode: ['', Validators.required],
    phoneNumber: [''],
    paymentMethod: ['Stripe', Validators.required]
  });

  readonly authForm = this.fb.group({
    shippingAddressId: ['', Validators.required],
    paymentMethod: ['Stripe', Validators.required],
    notes: ['']
  });

  couponCode = '';

  ngOnInit(): void {
    this.couponCode = this.route.snapshot.queryParamMap.get('coupon') ?? '';
    this.isGuest.set(!this.auth.isAuthenticated());

    if (this.auth.isAuthenticated()) {
      this.addressService.getAll().subscribe({
        next: (addrs) => {
          this.addresses.set(addrs);
          const defaultAddr = addrs.find((a) => a.isDefault) ?? addrs[0];
          if (defaultAddr) {
            this.authForm.patchValue({ shippingAddressId: defaultAddr.id });
          }
          this.loadPreview();
        },
        error: () => this.loading.set(false)
      });
    } else {
      if (this.cartState.guestItemsForCheckout().length === 0) {
        this.router.navigate(['/cart']);
        return;
      }
      this.loadPreview();
    }
  }

  loadPreview(): void {
    this.loading.set(true);
    const request = this.isGuest()
      ? { couponCode: this.couponCode || null, items: this.cartState.guestItemsForCheckout() }
      : { couponCode: this.couponCode || null, shippingAddressId: this.authForm.value.shippingAddressId || null };

    const call = this.isGuest()
      ? this.checkoutService.previewGuest(request)
      : this.checkoutService.preview(request);

    call.subscribe({
      next: (p) => {
        this.preview.set(p);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        this.snackBar.open(err?.message ?? 'Could not load checkout', 'Close', { duration: 5000 });
      }
    });
  }

  onAddressChange(): void {
    this.loadPreview();
  }

  placeOrder(): void {
    if (this.placing()) {
      return;
    }

    if (this.isGuest()) {
      if (this.guestForm.invalid) {
        this.guestForm.markAllAsTouched();
        return;
      }
      const g = this.guestForm.getRawValue();
      this.placing.set(true);
      this.checkoutService
        .placeGuestOrder({
          email: g.email!,
          firstName: g.firstName!,
          lastName: g.lastName!,
          shippingAddress: {
            street: g.street!,
            street2: g.street2 || null,
            city: g.city!,
            state: g.state!,
            country: g.country!,
            postalCode: g.postalCode!,
            phoneNumber: g.phoneNumber || null
          },
          items: this.cartState.guestItemsForCheckout(),
          couponCode: this.couponCode || null,
          notes: null,
          paymentMethod: this.paymentMethodFromGuest()
        })
        .subscribe({
          next: (result) => this.onSuccess(result, true),
          error: (err) => this.onError(err)
        });
      return;
    }

    if (this.authForm.invalid) {
      this.authForm.markAllAsTouched();
      return;
    }

    const a = this.authForm.getRawValue();
    this.placing.set(true);
    this.checkoutService
      .placeOrder({
        shippingAddressId: a.shippingAddressId!,
        couponCode: this.couponCode || null,
        notes: a.notes || null,
        paymentMethod: a.paymentMethod!
      })
      .subscribe({
        next: (result) => this.onSuccess(result, false),
        error: (err) => this.onError(err)
      });
  }

  private onSuccess(result: CheckoutResult, wasGuest: boolean): void {
    this.placing.set(false);
    if (wasGuest) {
      this.cartState.clearGuestCart();
    } else {
      this.cartState.refresh();
    }

    const email = wasGuest ? this.guestForm.getRawValue().email : undefined;

    if (result.requiresOnlinePayment) {
      void this.router.navigate(['/checkout/payment'], {
        queryParams: { group: result.checkoutGroupId },
        state: {
          grandTotal: result.grandTotal,
          paymentMethod: result.paymentMethod,
          orders: result.orders,
          customerEmail: email
        }
      });
      return;
    }

    void this.router.navigate(['/checkout/confirmation'], {
      state: { orders: result.orders, grandTotal: result.grandTotal, paid: true }
    });
  }

  private paymentMethodFromGuest(): string {
    return this.guestForm.getRawValue().paymentMethod ?? 'Stripe';
  }

  private onError(err: { message?: string }): void {
    this.placing.set(false);
    this.snackBar.open(err?.message ?? 'Checkout failed', 'Close', { duration: 5000 });
  }
}
