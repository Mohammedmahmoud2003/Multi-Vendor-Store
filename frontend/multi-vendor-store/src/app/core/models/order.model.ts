export interface OrderSummary {
  id: string;
  orderNumber: string;
  status: string;
  paymentStatus: string;
  totalAmount: number;
  itemCount: number;
  sellerName: string;
  createdAt: string;
  deliveredAt?: string | null;
}

export interface OrderItem {
  id: string;
  productId: string;
  productName: string;
  sku: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface OrderStatusHistory {
  id: string;
  fromStatus: string;
  toStatus: string;
  note?: string | null;
  changedAt: string;
}

export interface OrderTrackingStep {
  status: string;
  label: string;
  isCompleted: boolean;
  isCurrent: boolean;
  completedAt?: string | null;
}

export interface OrderTracking {
  id: string;
  orderNumber: string;
  status: string;
  paymentStatus: string;
  sellerName: string;
  totalAmount: number;
  createdAt: string;
  shippedAt?: string | null;
  deliveredAt?: string | null;
  statusHistory: OrderStatusHistory[];
  steps: OrderTrackingStep[];
}

export interface AdminOrderSummary {
  id: string;
  orderNumber: string;
  status: string;
  paymentStatus: string;
  customerEmail: string;
  customerName: string;
  sellerName: string;
  totalAmount: number;
  itemCount: number;
  createdAt: string;
}

export interface UpdateOrderStatusRequest {
  status: string;
  note?: string | null;
}

export interface CancelOrderRequest {
  reason?: string | null;
}

export const ORDER_STATUSES = ['Pending', 'Processing', 'Shipped', 'Delivered', 'Cancelled'] as const;

export interface OrderDetail {
  id: string;
  orderNumber: string;
  status: string;
  paymentStatus: string;
  subTotal: number;
  discountAmount: number;
  taxAmount: number;
  shippingAmount: number;
  totalAmount: number;
  sellerName: string;
  shippingStreet: string;
  shippingCity: string;
  shippingState: string;
  shippingCountry: string;
  shippingPostalCode: string;
  notes?: string | null;
  createdAt: string;
  shippedAt?: string | null;
  deliveredAt?: string | null;
  items: OrderItem[];
  statusHistory?: OrderStatusHistory[];
}
