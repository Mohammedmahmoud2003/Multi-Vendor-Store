export interface Category {
  id: string;
  name: string;
  slug: string;
  description?: string | null;
  imageUrl?: string | null;
  parentCategoryId?: string | null;
  isActive: boolean;
  displayOrder?: number;
}

export interface CategoryTree extends Category {
  displayOrder: number;
  subCategories: CategoryTree[];
}

export interface CreateCategoryRequest {
  name: string;
  description?: string;
  imageUrl?: string;
  parentCategoryId?: string;
  isActive: boolean;
  displayOrder: number;
}

export type UpdateCategoryRequest = CreateCategoryRequest;
