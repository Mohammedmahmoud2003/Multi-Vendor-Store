import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Category, CategoryTree, CreateCategoryRequest, UpdateCategoryRequest } from '../core/models/category.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly api = inject(ApiService);

  getTree(activeOnly = true): Observable<CategoryTree[]> {
    return this.api.get<CategoryTree[]>('categories/tree', { activeOnly });
  }

  getAll(): Observable<Category[]> {
    return this.api.get<Category[]>('categories');
  }

  create(request: CreateCategoryRequest): Observable<Category> {
    return this.api.post<Category>('categories', request);
  }

  update(id: string, request: UpdateCategoryRequest): Observable<Category> {
    return this.api.put<Category>(`categories/${id}`, request);
  }

  delete(id: string): Observable<unknown> {
    return this.api.delete<unknown>(`categories/${id}`);
  }
}
