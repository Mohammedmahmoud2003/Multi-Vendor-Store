export interface CheckoutLine {
  productId: string;
  productName: string;
  primaryImageUrl?: string | null;
  sellerId: string;
  sellerName: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface CheckoutPreview {
  subTotal: number;
  discountAmount: number;
  taxAmount: number;
  shippingAmount: number;
  totalAmount: number;
  appliedCouponCode?: string | null;
  couponMessage?: string | null;
  items: CheckoutLine[];
}

export interface CheckoutPreviewRequest {
  couponCode?: string | null;
  shippingAddressId?: string | null;
  items?: { productId: string; quantity: number }[];
}

export interface ShippingAddressInput {
  street: string;
  street2?: string | null;
  city: string;
  state: string;
  country: string;
  postalCode: string;
  phoneNumber?: string | null;
}

export interface PlaceCheckoutRequest {
  shippingAddressId?: string | null;
  shippingAddress?: ShippingAddressInput | null;
  couponCode?: string | null;
  notes?: string | null;
  paymentMethod: string;
}

export interface GuestCheckoutRequest {
  email: string;
  firstName: string;
  lastName: string;
  shippingAddress: ShippingAddressInput;
  items: { productId: string; quantity: number }[];
  couponCode?: string | null;
  notes?: string | null;
  paymentMethod: string;
}

export interface PlacedOrder {
  id: string;
  orderNumber: string;
  sellerName: string;
  totalAmount: number;
}

export interface CheckoutResult {
  checkoutGroupId: string;
  orders: PlacedOrder[];
  orderIds: string[];
  paymentIds: string[];
  grandTotal: number;
  requiresOnlinePayment: boolean;
  paymentMethod: string;
}
