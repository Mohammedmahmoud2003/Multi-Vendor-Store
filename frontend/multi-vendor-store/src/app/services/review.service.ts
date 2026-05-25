import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateReviewRequest, Review, UpdateReviewRequest } from '../core/models/review.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class ReviewService {
  private readonly api = inject(ApiService);

  getByProduct(productId: string): Observable<Review[]> {
    return this.api.get<Review[]>(`reviews/product/${productId}`);
  }

  getMyReviews(): Observable<Review[]> {
    return this.api.get<Review[]>('reviews/my');
  }

  create(request: CreateReviewRequest): Observable<Review> {
    return this.api.post<Review>('reviews', request);
  }

  update(id: string, request: UpdateReviewRequest): Observable<Review> {
    return this.api.put<Review>(`reviews/${id}`, request);
  }

  delete(id: string): Observable<unknown> {
    return this.api.delete<unknown>(`reviews/${id}`);
  }
}
