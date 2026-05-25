import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  CheckoutPreview,
  CheckoutPreviewRequest,
  CheckoutResult,
  GuestCheckoutRequest,
  PlaceCheckoutRequest
} from '../core/models/checkout.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class CheckoutService {
  private readonly api = inject(ApiService);

  preview(request: CheckoutPreviewRequest): Observable<CheckoutPreview> {
    return this.api.post<CheckoutPreview>('checkout/preview', request);
  }

  previewGuest(request: CheckoutPreviewRequest): Observable<CheckoutPreview> {
    return this.api.post<CheckoutPreview>('checkout/preview/guest', request);
  }

  placeOrder(request: PlaceCheckoutRequest): Observable<CheckoutResult> {
    return this.api.post<CheckoutResult>('checkout', request);
  }

  placeGuestOrder(request: GuestCheckoutRequest): Observable<CheckoutResult> {
    return this.api.post<CheckoutResult>('checkout/guest', request);
  }
}
