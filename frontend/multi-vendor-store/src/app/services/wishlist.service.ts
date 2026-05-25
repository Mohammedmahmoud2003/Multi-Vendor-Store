import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { WishlistItem } from '../core/models/product-summary.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class WishlistService {
  private readonly api = inject(ApiService);

  getAll(): Observable<WishlistItem[]> {
    return this.api.get<WishlistItem[]>('wishlist');
  }

  exists(productId: string): Observable<{ exists: boolean }> {
    return this.api.get<{ exists: boolean }>(`wishlist/${productId}/exists`);
  }

  add(productId: string): Observable<WishlistItem> {
    return this.api.post<WishlistItem>(`wishlist/${productId}`, {});
  }

  remove(productId: string): Observable<unknown> {
    return this.api.delete<unknown>(`wishlist/${productId}`);
  }
}
