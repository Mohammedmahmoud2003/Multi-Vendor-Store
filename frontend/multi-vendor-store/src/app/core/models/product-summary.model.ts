export interface ProductSummary {
  id: string;
  name: string;
  slug: string;
  price: number;
  compareAtPrice?: number | null;
  primaryImageUrl?: string | null;
  averageRating: number;
  sellerName: string;
  isActive: boolean;
}

export interface WishlistItem {
  id: string;
  productId: string;
  createdAt: string;
  product: ProductSummary;
}

export interface FavoriteItem {
  id: string;
  productId: string;
  createdAt: string;
  product: ProductSummary;
}
