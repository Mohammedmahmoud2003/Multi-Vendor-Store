import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PaginatedResult } from '../core/models/api-response.model';
import {
  SellerDashboard,
  SellerEarnings,
  SellerPayoutRequest,
  SellerPayoutRequestResult,
  SellerPayoutSummary,
  SellerReports
} from '../core/models/seller.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class SellerService {
  private readonly api = inject(ApiService);

  getDashboard(from?: string, to?: string): Observable<SellerDashboard> {
    return this.api.get<SellerDashboard>('seller/dashboard', this.toDateParams(from, to));
  }

  getEarnings(from?: string, to?: string): Observable<SellerEarnings> {
    return this.api.get<SellerEarnings>('seller/earnings', this.toDateParams(from, to));
  }

  getReports(from?: string, to?: string): Observable<SellerReports> {
    return this.api.get<SellerReports>('seller/reports', this.toDateParams(from, to));
  }

  getPayouts(
    page = 1,
    pageSize = 10,
    status?: string
  ): Observable<PaginatedResult<SellerPayoutSummary>> {
    const params: Record<string, string | number | boolean> = { pageNumber: page, pageSize };
    if (status) params['status'] = status;
    return this.api.get<PaginatedResult<SellerPayoutSummary>>('seller/payouts', params);
  }

  requestPayout(request: SellerPayoutRequest): Observable<{ payout: SellerPayoutSummary; availableBalance: number }> {
    return this.api.post<SellerPayoutRequestResult>('seller/payouts', request);
  }

  private toDateParams(from?: string, to?: string): Record<string, string> {
    const params: Record<string, string> = {};
    if (from) params['from'] = from;
    if (to) params['to'] = to;
    return params;
  }
}

