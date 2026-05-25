import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PaginatedResult } from '../core/models/api-response.model';
import { ProductFilter } from '../core/models/product-filter.model';
import {
  CreateProductRequest,
  Product,
  ProductDetail,
  ProductImage,
  UpdateInventoryRequest,
  UpdateProductRequest
} from '../core/models/product.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly api = inject(ApiService);

  search(filter: ProductFilter = {}): Observable<PaginatedResult<Product>> {
    return this.api.get<PaginatedResult<Product>>('products', this.toParams(filter));
  }

  getById(id: string): Observable<ProductDetail> {
    return this.api.get<ProductDetail>(`products/${id}`);
  }

  getForManagement(id: string): Observable<ProductDetail> {
    return this.api.get<ProductDetail>(`products/manage/${id}`);
  }

  getMyProducts(filter: ProductFilter = {}): Observable<PaginatedResult<Product>> {
    return this.api.get<PaginatedResult<Product>>('products/my', this.toParams(filter));
  }

  getAllForAdmin(filter: ProductFilter = {}): Observable<PaginatedResult<Product>> {
    return this.api.get<PaginatedResult<Product>>('products/admin/all', this.toParams(filter));
  }

  create(request: CreateProductRequest): Observable<ProductDetail> {
    return this.api.post<ProductDetail>('products', request);
  }

  update(id: string, request: UpdateProductRequest): Observable<ProductDetail> {
    return this.api.put<ProductDetail>(`products/${id}`, request);
  }

  delete(id: string): Observable<unknown> {
    return this.api.delete<unknown>(`products/${id}`);
  }

  updateInventory(id: string, request: UpdateInventoryRequest): Observable<ProductDetail> {
    return this.api.patch<ProductDetail>(`products/${id}/inventory`, request);
  }

  uploadImage(id: string, file: File, isPrimary = false, altText?: string): Observable<ProductImage> {
    const params: Record<string, string | boolean> = { isPrimary };
    if (altText) params['altText'] = altText;
    return this.api.upload<ProductImage>(`products/${id}/images`, file, 'file', params);
  }

  deleteImage(imageId: string): Observable<unknown> {
    return this.api.delete<unknown>(`products/images/${imageId}`);
  }

  private toParams(filter: ProductFilter): Record<string, string | number | boolean> {
    const params: Record<string, string | number | boolean> = {};
    if (filter.pageNumber) params['pageNumber'] = filter.pageNumber;
    if (filter.pageSize) params['pageSize'] = filter.pageSize;
    if (filter.searchTerm) params['searchTerm'] = filter.searchTerm;
    if (filter.sortBy) params['sortBy'] = filter.sortBy;
    if (filter.sortDescending !== undefined) params['sortDescending'] = filter.sortDescending;
    if (filter.categoryId) params['categoryId'] = filter.categoryId;
    if (filter.minPrice !== undefined) params['minPrice'] = filter.minPrice;
    if (filter.maxPrice !== undefined) params['maxPrice'] = filter.maxPrice;
    if (filter.minRating !== undefined) params['minRating'] = filter.minRating;
    if (filter.isFeatured !== undefined) params['isFeatured'] = filter.isFeatured;
    if (filter.inStockOnly) params['inStockOnly'] = filter.inStockOnly;
    return params;
  }
}
