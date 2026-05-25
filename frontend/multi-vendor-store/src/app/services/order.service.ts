import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PaginatedResult } from '../core/models/api-response.model';
import {
  AdminOrderSummary,
  CancelOrderRequest,
  OrderDetail,
  OrderSummary,
  OrderTracking,
  UpdateOrderStatusRequest
} from '../core/models/order.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly api = inject(ApiService);

  getMyOrders(page = 1, pageSize = 10, searchTerm?: string): Observable<PaginatedResult<OrderSummary>> {
    const params: Record<string, string | number | boolean> = { pageNumber: page, pageSize };
    if (searchTerm) params['searchTerm'] = searchTerm;
    return this.api.get<PaginatedResult<OrderSummary>>('orders/my', params);
  }

  getById(id: string): Observable<OrderDetail> {
    return this.api.get<OrderDetail>(`orders/${id}`);
  }

  track(id: string): Observable<OrderTracking> {
    return this.api.get<OrderTracking>(`orders/${id}/track`);
  }

  cancel(id: string, request: CancelOrderRequest = {}): Observable<OrderDetail> {
    return this.api.post<OrderDetail>(`orders/${id}/cancel`, request);
  }

  getAdminOrders(
    page = 1,
    pageSize = 20,
    status?: string,
    searchTerm?: string
  ): Observable<PaginatedResult<AdminOrderSummary>> {
    const params: Record<string, string | number | boolean> = { pageNumber: page, pageSize };
    if (status) params['status'] = status;
    if (searchTerm) params['searchTerm'] = searchTerm;
    return this.api.get<PaginatedResult<AdminOrderSummary>>('admin/orders', params);
  }

  getAdminOrderById(id: string): Observable<OrderDetail> {
    return this.api.get<OrderDetail>(`admin/orders/${id}`);
  }

  updateAdminOrderStatus(id: string, request: UpdateOrderStatusRequest): Observable<OrderDetail> {
    return this.api.patch<OrderDetail>(`admin/orders/${id}/status`, request);
  }

  getSellerOrders(
    page = 1,
    pageSize = 20,
    status?: string,
    searchTerm?: string
  ): Observable<PaginatedResult<AdminOrderSummary>> {
    const params: Record<string, string | number | boolean> = { pageNumber: page, pageSize };
    if (status) params['status'] = status;
    if (searchTerm) params['searchTerm'] = searchTerm;
    return this.api.get<PaginatedResult<AdminOrderSummary>>('seller/orders', params);
  }

  getSellerOrderById(id: string): Observable<OrderDetail> {
    return this.api.get<OrderDetail>(`seller/orders/${id}`);
  }

  updateSellerOrderStatus(id: string, request: UpdateOrderStatusRequest): Observable<OrderDetail> {
    return this.api.patch<OrderDetail>(`seller/orders/${id}/status`, request);
  }
}
