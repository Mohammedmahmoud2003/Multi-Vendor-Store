export interface ProductFilter {
  pageNumber?: number;
  pageSize?: number;
  searchTerm?: string;
  sortBy?: 'name' | 'price' | 'rating' | 'createdAt';
  sortDescending?: boolean;
  categoryId?: string;
  minPrice?: number;
  maxPrice?: number;
  minRating?: number;
  isFeatured?: boolean;
  inStockOnly?: boolean;
}
