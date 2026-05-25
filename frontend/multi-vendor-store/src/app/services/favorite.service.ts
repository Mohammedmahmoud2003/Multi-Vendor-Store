import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { FavoriteItem } from '../core/models/product-summary.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class FavoriteService {
  private readonly api = inject(ApiService);

  getAll(): Observable<FavoriteItem[]> {
    return this.api.get<FavoriteItem[]>('favorites');
  }

  exists(productId: string): Observable<{ exists: boolean }> {
    return this.api.get<{ exists: boolean }>(`favorites/${productId}/exists`);
  }

  add(productId: string): Observable<FavoriteItem> {
    return this.api.post<FavoriteItem>(`favorites/${productId}`, {});
  }

  remove(productId: string): Observable<unknown> {
    return this.api.delete<unknown>(`favorites/${productId}`);
  }
}
