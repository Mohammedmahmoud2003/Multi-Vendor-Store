import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Cart, CartItem } from '../core/models/cart.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly api = inject(ApiService);

  getCart(): Observable<Cart> {
    return this.api.get<Cart>('cart');
  }

  getCount(): Observable<{ count: number }> {
    return this.api.get<{ count: number }>('cart/count');
  }

  addItem(productId: string, quantity = 1): Observable<CartItem> {
    return this.api.post<CartItem>('cart/items', { productId, quantity });
  }

  updateQuantity(productId: string, quantity: number): Observable<CartItem> {
    return this.api.put<CartItem>(`cart/items/${productId}`, { quantity });
  }

  removeItem(productId: string): Observable<unknown> {
    return this.api.delete<unknown>(`cart/items/${productId}`);
  }

  clear(): Observable<unknown> {
    return this.api.delete<unknown>('cart/clear');
  }

  mergeGuestCart(items: { productId: string; quantity: number }[]): Observable<Cart> {
    return this.api.post<Cart>('cart/merge', { items });
  }
}
