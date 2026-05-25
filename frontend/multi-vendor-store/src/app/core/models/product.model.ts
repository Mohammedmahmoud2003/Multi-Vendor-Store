export interface Product {
  id: string;
  vendorId: string;
  vendorName: string;
  categoryId: string;
  categoryName: string;
  name: string;
  slug: string;
  description?: string;
  sku: string;
  price: number;
  compareAtPrice?: number;
  stockQuantity: number;
  lowStockThreshold: number;
  isActive: boolean;
  isFeatured: boolean;
  primaryImageUrl?: string;
  averageRating: number;
  reviewCount: number;
  totalSold: number;
}

export interface ProductImage {
  id: string;
  imageUrl: string;
  altText?: string | null;
  isPrimary: boolean;
  displayOrder: number;
}

export interface ProductSpecification {
  id?: string;
  name: string;
  value: string;
  displayOrder: number;
}

export interface ProductDetail extends Product {
  shortDescription?: string | null;
  images: ProductImage[];
  specifications: ProductSpecification[];
}

export interface ProductSpecificationInput {
  name: string;
  value: string;
  displayOrder: number;
}

export interface CreateProductRequest {
  sellerId?: string;
  categoryId: string;
  name: string;
  shortDescription?: string;
  description?: string;
  sku: string;
  price: number;
  compareAtPrice?: number;
  stockQuantity: number;
  lowStockThreshold?: number;
  isFeatured: boolean;
  specifications: ProductSpecificationInput[];
}

export interface UpdateProductRequest {
  categoryId: string;
  name: string;
  shortDescription?: string;
  description?: string;
  sku: string;
  price: number;
  compareAtPrice?: number;
  stockQuantity: number;
  lowStockThreshold: number;
  isActive: boolean;
  isFeatured: boolean;
  specifications: ProductSpecificationInput[];
}

export interface UpdateInventoryRequest {
  stockQuantity: number;
  lowStockThreshold: number;
}
