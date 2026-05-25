import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { PaymentService } from '../../../services/payment.service';

@Component({
  selector: 'app-payment-success',
  standalone: true,
  imports: [MatProgressSpinnerModule],
  template: `
    <div class="max-w-md mx-auto px-4 py-24 text-center">
      <mat-spinner class="mx-auto" diameter="48" />
      <p class="mt-4 text-slate-600">Confirming your payment...</p>
    </div>
  `
})
export class PaymentSuccessComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly paymentService = inject(PaymentService);
  private readonly message = signal('');

  ngOnInit(): void {
    const group = this.route.snapshot.queryParamMap.get('group');
    const provider = this.route.snapshot.queryParamMap.get('provider');
    const paymentIntent =
      this.route.snapshot.queryParamMap.get('payment_intent') ??
      this.route.snapshot.queryParamMap.get('session_id');

    if (!group) {
      void this.router.navigate(['/']);
      return;
    }

    if (provider === 'paypal') {
      const token = this.route.snapshot.queryParamMap.get('token');
      if (token) {
        this.paymentService
          .capturePayPal({ checkoutGroupId: group, payPalOrderId: token })
          .subscribe({
            next: (r) => this.finish(r.grandTotal),
            error: () => void this.router.navigate(['/checkout/payment'], { queryParams: { group } })
          });
        return;
      }
    }

    if (paymentIntent?.startsWith('mock')) {
      this.paymentService
        .confirmStripe({ checkoutGroupId: group, paymentIntentId: paymentIntent })
        .subscribe({
          next: (r) => this.finish(r.grandTotal),
          error: () => void this.router.navigate(['/checkout/payment'], { queryParams: { group } })
        });
      return;
    }

    if (paymentIntent) {
      this.paymentService
        .confirmStripe({ checkoutGroupId: group, paymentIntentId: paymentIntent })
        .subscribe({
          next: (r) => this.finish(r.grandTotal),
          error: () => void this.router.navigate(['/checkout/payment'], { queryParams: { group } })
        });
      return;
    }

    void this.router.navigate(['/checkout/payment'], { queryParams: { group } });
  }

  private finish(grandTotal: number): void {
    void this.router.navigate(['/checkout/confirmation'], {
      state: { grandTotal, paid: true }
    });
  }
}
