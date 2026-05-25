import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PaginatedResult } from '../core/models/api-response.model';
import {
  AdminAnalyticsOverview,
  AdminUser,
  PromoCoupon,
  SiteBanner
} from '../core/models/admin.model';
import { AdminOrderSummary, UpdateOrderStatusRequest } from '../core/models/order.model';
import { OrderDetail } from '../core/models/order.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly api = inject(ApiService);

  getAnalytics(from?: string, to?: string): Observable<AdminAnalyticsOverview> {
    const params: Record<string, string> = {};
    if (from) params['from'] = from;
    if (to) params['to'] = to;
    return this.api.get<AdminAnalyticsOverview>('admin/analytics/overview', params);
  }

  getUsers(
    page = 1,
    pageSize = 20,
    role?: string,
    searchTerm?: string,
    includeDeleted = false
  ): Observable<PaginatedResult<AdminUser>> {
    const params: Record<string, string | number | boolean> = {
      pageNumber: page,
      pageSize,
      includeDeleted
    };
    if (role) params['role'] = role;
    if (searchTerm) params['searchTerm'] = searchTerm;
    return this.api.get<PaginatedResult<AdminUser>>('admin/users', params);
  }

  updateUser(
    id: string,
    body: { firstName?: string; lastName?: string; isActive?: boolean }
  ): Observable<AdminUser> {
    return this.api.put<AdminUser>(`admin/users/${id}`, body);
  }

  updateUserRoles(id: string, roles: string[]): Observable<AdminUser> {
    return this.api.put<AdminUser>(`admin/users/${id}/roles`, { roles });
  }

  approveSeller(id: string): Observable<AdminUser> {
    return this.api.post<AdminUser>(`admin/users/${id}/approve-seller`, {});
  }

  rejectSeller(id: string): Observable<AdminUser> {
    return this.api.post<AdminUser>(`admin/users/${id}/reject-seller`, {});
  }

  restrictUser(id: string): Observable<void> {
    return this.api.post<void>(`admin/users/${id}/restrict`, {});
  }

  unrestrictUser(id: string): Observable<void> {
    return this.api.post<void>(`admin/users/${id}/unrestrict`, {});
  }

  deleteUser(id: string): Observable<void> {
    return this.api.delete<void>(`admin/users/${id}`);
  }

  restoreUser(id: string): Observable<void> {
    return this.api.post<void>(`admin/users/${id}/restore`, {});
  }

  getCoupons(
    page = 1,
    pageSize = 20,
    isActive?: boolean,
    searchTerm?: string
  ): Observable<PaginatedResult<PromoCoupon>> {
    const params: Record<string, string | number | boolean> = { pageNumber: page, pageSize };
    if (isActive !== undefined) params['isActive'] = isActive;
    if (searchTerm) params['searchTerm'] = searchTerm;
    return this.api.get<PaginatedResult<PromoCoupon>>('admin/coupons', params);
  }

  createCoupon(body: Record<string, unknown>): Observable<PromoCoupon> {
    return this.api.post<PromoCoupon>('admin/coupons', body);
  }

  updateCoupon(id: string, body: Record<string, unknown>): Observable<PromoCoupon> {
    return this.api.put<PromoCoupon>(`admin/coupons/${id}`, body);
  }

  deleteCoupon(id: string): Observable<void> {
    return this.api.delete<void>(`admin/coupons/${id}`);
  }

  getBanners(): Observable<SiteBanner[]> {
    return this.api.get<SiteBanner[]>('admin/banners');
  }

  createBanner(body: Record<string, unknown>): Observable<SiteBanner> {
    return this.api.post<SiteBanner>('admin/banners', body);
  }

  updateBanner(id: string, body: Record<string, unknown>): Observable<SiteBanner> {
    return this.api.put<SiteBanner>(`admin/banners/${id}`, body);
  }

  deleteBanner(id: string): Observable<void> {
    return this.api.delete<void>(`admin/banners/${id}`);
  }

  uploadBannerImage(file: File): Observable<{ imageUrl: string }> {
    return this.api.upload<{ imageUrl: string }>('admin/banners/upload-image', file);
  }

  getOrders(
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

  updateOrderStatus(id: string, request: UpdateOrderStatusRequest): Observable<OrderDetail> {
    return this.api.patch<OrderDetail>(`admin/orders/${id}/status`, request);
  }
}
