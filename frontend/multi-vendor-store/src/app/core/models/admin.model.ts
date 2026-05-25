export interface AdminAnalyticsOverview {
  totalRevenue: number;
  totalOrders: number;
  totalCustomers: number;
  totalProducts: number;
  totalSellers: number;
  pendingOrders: number;
  averageOrderValue: number;
  revenueChart: RevenueChartPoint[];
  ordersByStatus: OrdersByStatus[];
  topProducts: TopProduct[];
  topSellers: TopSeller[];
}

export interface RevenueChartPoint {
  label: string;
  revenue: number;
  orderCount: number;
}

export interface OrdersByStatus {
  status: string;
  count: number;
}

export interface TopProduct {
  productId: string;
  productName: string;
  quantitySold: number;
  revenue: number;
}

export interface TopSeller {
  sellerId: string;
  storeName: string;
  orderCount: number;
  revenue: number;
}

export interface AdminUser {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  isActive: boolean;
  isDeleted: boolean;
  isLockedOut: boolean;
  emailConfirmed: boolean;
  roles: string[];
  sellerStoreName?: string | null;
  sellerIsApproved?: boolean | null;
  sellerStatus?: string | null;
  createdAt: string;
}

export interface PromoCoupon {
  id: string;
  code: string;
  name: string;
  description?: string | null;
  discountType: string;
  discountValue: number;
  minimumOrderAmount?: number | null;
  maximumDiscountAmount?: number | null;
  usageLimit?: number | null;
  usedCount: number;
  validFrom: string;
  validTo: string;
  isActive: boolean;
  sellerId?: string | null;
  sellerName?: string | null;
}

export interface SiteBanner {
  id: string;
  title: string;
  subtitle?: string | null;
  imageUrl: string;
  linkUrl?: string | null;
  buttonText?: string | null;
  displayOrder: number;
  isActive: boolean;
  validFrom?: string | null;
  validTo?: string | null;
}
