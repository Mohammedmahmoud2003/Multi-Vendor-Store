import { ProductSummary } from './product-summary.model';

export interface CartItem {
  id: string;
  productId: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
  product?: ProductSummary | null;
}

export interface Cart {
  id: string;
  itemCount: number;
  subTotal: number;
  items: CartItem[];
}

export interface GuestCartLine {
  productId: string;
  quantity: number;
  productName?: string;
  unitPrice?: number;
  primaryImageUrl?: string | null;
}
