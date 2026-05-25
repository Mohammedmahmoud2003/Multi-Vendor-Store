export interface SellerChartPoint {
  label: string;
  revenue: number;
  orderCount: number;
}

export interface SellerCount {
  label: string;
  count: number;
}

export interface SellerTopProduct {
  productId: string;
  productName: string;
  sku: string;
  quantitySold: number;
  revenue: number;
  stockQuantity: number;
  isLowStock: boolean;
}

export interface SellerOrderSummary {
  id: string;
  orderNumber: string;
  customerName: string;
  customerEmail: string;
  status: string;
  paymentStatus: string;
  totalAmount: number;
  itemCount: number;
  createdAt: string;
}

export interface SellerProductSummary {
  id: string;
  name: string;
  sku: string;
  price: number;
  stockQuantity: number;
  lowStockThreshold: number;
  isActive: boolean;
  isFeatured: boolean;
  primaryImageUrl?: string | null;
  totalSold: number;
}

export interface SellerPayoutSummary {
  id: string;
  payoutReference: string;
  amount: number;
  currency: string;
  method: string;
  status: string;
  note?: string | null;
  failureReason?: string | null;
  requestedAt: string;
  processedAt?: string | null;
}

export interface SellerEarnings {
  from: string;
  to: string;
  grossRevenue: number;
  commissionAmount: number;
  netEarnings: number;
  paidOut: number;
  pendingPayout: number;
  availableBalance: number;
  averageOrderValue: number;
  revenueChart: SellerChartPoint[];
}

export interface SellerDashboard {
  storeName: string;
  isApproved: boolean;
  isActive: boolean;
  commissionRate: number;
  totalProducts: number;
  activeProducts: number;
  lowStockProducts: number;
  totalOrders: number;
  pendingOrders: number;
  deliveredOrders: number;
  grossRevenue: number;
  netEarnings: number;
  paidOut: number;
  pendingPayout: number;
  availableBalance: number;
  revenueChart: SellerChartPoint[];
  ordersByStatus: SellerCount[];
  topProducts: SellerTopProduct[];
  recentOrders: SellerOrderSummary[];
  recentProducts: SellerProductSummary[];
  recentPayouts: SellerPayoutSummary[];
}

export interface SellerReports {
  from: string;
  to: string;
  grossRevenue: number;
  commissionAmount: number;
  netEarnings: number;
  paidOut: number;
  pendingPayout: number;
  availableBalance: number;
  averageOrderValue: number;
  totalOrders: number;
  deliveredOrders: number;
  cancelledOrders: number;
  lowStockProducts: number;
  revenueChart: SellerChartPoint[];
  ordersByStatus: SellerCount[];
  topProducts: SellerTopProduct[];
  lowStockProductList: SellerProductSummary[];
  recentOrders: SellerOrderSummary[];
  payouts: SellerPayoutSummary[];
}

export interface SellerPayoutRequest {
  amount: number;
  method: string;
  note?: string | null;
  currency?: string;
}

export interface SellerPayoutRequestResult {
  payout: SellerPayoutSummary;
  availableBalance: number;
}

export const SELLER_PAYOUT_METHODS = ['BankTransfer', 'PayPal', 'Manual'] as const;
export const SELLER_PAYOUT_STATUSES = ['Pending', 'Approved', 'Processing', 'Paid', 'Rejected', 'Cancelled', 'Failed'] as const;

