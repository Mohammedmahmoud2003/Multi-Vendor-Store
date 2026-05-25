import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  CapturePayPalOrderRequest,
  ConfirmStripePaymentRequest,
  InitiatePaymentRequest,
  PaymentConfig,
  PaymentConfirmationResult,
  PaymentRecord,
  PayPalOrderResponse,
  StripeCheckoutSessionResponse,
  StripePaymentIntentResponse
} from '../core/models/payment.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private readonly api = inject(ApiService);

  getConfig(): Observable<PaymentConfig> {
    return this.api.get<PaymentConfig>('payments/config');
  }

  getMyPayments(): Observable<PaymentRecord[]> {
    return this.api.get<PaymentRecord[]>('payments/my');
  }

  getById(id: string): Observable<PaymentRecord> {
    return this.api.get<PaymentRecord>(`payments/${id}`);
  }

  createStripeIntent(request: InitiatePaymentRequest): Observable<StripePaymentIntentResponse> {
    return this.api.post<StripePaymentIntentResponse>('payments/stripe/payment-intent', request);
  }

  createStripeCheckout(request: InitiatePaymentRequest): Observable<StripeCheckoutSessionResponse> {
    return this.api.post<StripeCheckoutSessionResponse>('payments/stripe/checkout-session', request);
  }

  confirmStripe(request: ConfirmStripePaymentRequest): Observable<PaymentConfirmationResult> {
    return this.api.post<PaymentConfirmationResult>('payments/stripe/confirm', request);
  }

  createPayPalOrder(request: InitiatePaymentRequest): Observable<PayPalOrderResponse> {
    return this.api.post<PayPalOrderResponse>('payments/paypal/create-order', request);
  }

  capturePayPal(request: CapturePayPalOrderRequest): Observable<PaymentConfirmationResult> {
    return this.api.post<PaymentConfirmationResult>('payments/paypal/capture', request);
  }
}
