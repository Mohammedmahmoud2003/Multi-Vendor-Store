import { CurrencyPipe } from '@angular/common';
import { AfterViewInit, Component, ElementRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { loadStripe, Stripe, StripeElements } from '@stripe/stripe-js';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTabsModule } from '@angular/material/tabs';
import { PaymentConfig } from '../../../core/models/payment.model';
import { PaymentService } from '../../../services/payment.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

declare global {
  interface Window {
    paypal?: {
      Buttons: (config: {
        createOrder: () => Promise<string>;
        onApprove: (data: { orderID: string }) => Promise<void>;
        onError: (err: unknown) => void;
      }) => { render: (selector: string) => Promise<void> };
    };
  }
}

@Component({
  selector: 'app-payment',
  standalone: true,
  imports: [
    CurrencyPipe,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTabsModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './payment.component.html',
  styleUrl: './payment.component.scss'
})
export class PaymentComponent implements OnInit, AfterViewInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly paymentService = inject(PaymentService);
  private readonly snackBar = inject(MatSnackBar);

  readonly stripeMount = viewChild<ElementRef<HTMLDivElement>>('stripeMount');
  readonly paypalMount = viewChild<ElementRef<HTMLDivElement>>('paypalMount');

  readonly loading = signal(true);
  readonly paying = signal(false);
  readonly config = signal<PaymentConfig | null>(null);
  readonly checkoutGroupId = signal('');
  readonly grandTotal = signal(0);
  readonly paymentMethod = signal('Stripe');
  readonly customerEmail = signal<string | null>(null);

  private stripe: Stripe | null = null;
  private elements: StripeElements | null = null;
  private paymentIntentId = '';
  private clientSecret = '';
  private payPalOrderId = '';

  ngOnInit(): void {
    const group = this.route.snapshot.queryParamMap.get('group');
    if (!group) {
      void this.router.navigate(['/cart']);
      return;
    }

    const nav = this.router.getCurrentNavigation();
    const state = (nav?.extras?.state ?? history.state) as {
      grandTotal?: number;
      paymentMethod?: string;
      customerEmail?: string;
    };

    this.checkoutGroupId.set(group);
    this.grandTotal.set(state?.grandTotal ?? 0);
    this.paymentMethod.set(state?.paymentMethod ?? 'Stripe');
    this.customerEmail.set(state?.customerEmail ?? null);

    this.paymentService.getConfig().subscribe({
      next: (c) => {
        this.config.set(c);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  ngAfterViewInit(): void {
    setTimeout(() => this.initProviders(), 100);
  }

  async payWithStripeCheckout(): Promise<void> {
    this.paying.set(true);
    this.paymentService
      .createStripeCheckout({
        checkoutGroupId: this.checkoutGroupId(),
        provider: 'Stripe',
        customerEmail: this.customerEmail()
      })
      .subscribe({
        next: (session) => {
          window.location.href = session.url;
        },
        error: (err) => {
          this.paying.set(false);
          this.snackBar.open(err?.message ?? 'Could not start Stripe Checkout', 'Close', { duration: 5000 });
        }
      });
  }

  async confirmStripeElement(): Promise<void> {
    if (!this.stripe || !this.elements || !this.clientSecret) {
      return;
    }

    this.paying.set(true);
    const { error, paymentIntent } = await this.stripe.confirmPayment({
      elements: this.elements,
      confirmParams: {
        return_url: `${window.location.origin}/checkout/payment/success?group=${this.checkoutGroupId()}`
      },
      redirect: 'if_required'
    });

    if (error) {
      this.paying.set(false);
      this.snackBar.open(error.message ?? 'Payment failed', 'Close', { duration: 5000 });
      return;
    }

    const intentId = paymentIntent?.id ?? this.paymentIntentId;
    this.finalizeStripe(intentId);
  }

  private initProviders(): void {
    const cfg = this.config();
    if (!cfg) {
      return;
    }

    if (cfg.stripeEnabled && (this.paymentMethod() === 'Stripe' || this.paymentMethod() === 'CreditCard')) {
      void this.setupStripe(cfg);
    }

    if (cfg.payPalEnabled && this.paymentMethod() === 'PayPal') {
      void this.setupPayPal();
    }
  }

  private async setupStripe(cfg: PaymentConfig): Promise<void> {
    this.paymentService
      .createStripeIntent({
        checkoutGroupId: this.checkoutGroupId(),
        provider: 'Stripe',
        customerEmail: this.customerEmail()
      })
      .subscribe({
        next: async (intent) => {
          this.paymentIntentId = intent.paymentIntentId;
          this.clientSecret = intent.clientSecret;

          if (intent.isMock || cfg.useMockPayments) {
            return;
          }

          if (!cfg.stripePublishableKey) {
            return;
          }

          this.stripe = await loadStripe(cfg.stripePublishableKey);
          if (!this.stripe) {
            return;
          }

          this.elements = this.stripe.elements({
            clientSecret: intent.clientSecret,
            appearance: { theme: 'stripe' }
          });
          const paymentElement = this.elements.create('payment');
          const mount = this.stripeMount()?.nativeElement;
          if (mount) {
            paymentElement.mount(mount);
          }
        },
        error: (err) =>
          this.snackBar.open(err?.message ?? 'Stripe setup failed', 'Close', { duration: 5000 })
      });
  }

  private async setupPayPal(): Promise<void> {
    await this.loadPayPalScript();
    this.paymentService
      .createPayPalOrder({
        checkoutGroupId: this.checkoutGroupId(),
        provider: 'PayPal',
        customerEmail: this.customerEmail()
      })
      .subscribe({
        next: (order) => {
          this.payPalOrderId = order.payPalOrderId;
          const cfg = this.config();
          if (!cfg?.payPalClientId || order.isMock) {
            return;
          }

          if (!window.paypal) {
            return;
          }

          window.paypal
            .Buttons({
              createOrder: () => Promise.resolve(order.payPalOrderId),
              onApprove: async () => {
                this.paying.set(true);
                this.paymentService
                  .capturePayPal({
                    checkoutGroupId: this.checkoutGroupId(),
                    payPalOrderId: order.payPalOrderId
                  })
                  .subscribe({
                    next: (result) => this.goToConfirmation(result),
                    error: (err) => {
                      this.paying.set(false);
                      this.snackBar.open(err?.message ?? 'PayPal capture failed', 'Close', { duration: 5000 });
                    }
                  });
              },
              onError: () => {
                this.snackBar.open('PayPal error occurred', 'Close', { duration: 5000 });
              }
            })
            .render('#paypal-button-container');
        }
      });
  }

  confirmMockPayment(): void {
    this.paying.set(true);
    if (this.paymentMethod() === 'PayPal') {
      this.paymentService
        .capturePayPal({
          checkoutGroupId: this.checkoutGroupId(),
          payPalOrderId: this.payPalOrderId || `mock_paypal_${this.checkoutGroupId()}`
        })
        .subscribe({
          next: (r) => this.goToConfirmation(r),
          error: (err) => {
            this.paying.set(false);
            this.snackBar.open(err?.message ?? 'Failed', 'Close', { duration: 5000 });
          }
        });
      return;
    }

    this.finalizeStripe(this.paymentIntentId || `mock_pi_${this.checkoutGroupId()}`);
  }

  private finalizeStripe(paymentIntentId: string): void {
    this.paymentService
      .confirmStripe({
        checkoutGroupId: this.checkoutGroupId(),
        paymentIntentId
      })
      .subscribe({
        next: (result) => this.goToConfirmation(result),
        error: (err) => {
          this.paying.set(false);
          this.snackBar.open(err?.message ?? 'Payment verification failed', 'Close', { duration: 5000 });
        }
      });
  }

  private goToConfirmation(result: { orders?: unknown; grandTotal: number }): void {
    this.paying.set(false);
    void this.router.navigate(['/checkout/confirmation'], {
      state: { grandTotal: result.grandTotal, paid: true }
    });
  }

  private loadPayPalScript(): Promise<void> {
    const clientId = this.config()?.payPalClientId;
    if (!clientId || document.getElementById('paypal-sdk')) {
      return Promise.resolve();
    }

    return new Promise((resolve, reject) => {
      const script = document.createElement('script');
      script.id = 'paypal-sdk';
      script.src = `https://www.paypal.com/sdk/js?client-id=${clientId}&currency=USD`;
      script.onload = () => resolve();
      script.onerror = () => reject();
      document.body.appendChild(script);
    });
  }
}
