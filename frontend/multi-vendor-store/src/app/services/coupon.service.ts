import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CouponValidationResult, ValidateCouponRequest } from '../core/models/coupon.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class CouponService {
  private readonly api = inject(ApiService);

  validate(request: ValidateCouponRequest): Observable<CouponValidationResult> {
    return this.api.post<CouponValidationResult>('coupons/validate', request);
  }
}
