export interface AppNotification {
  id: string;
  title: string;
  message: string;
  type: string;
  isRead: boolean;
  createdAt: string;
  relatedEntityId?: string | null;
  relatedEntityType?: string | null;
}

export interface OrderRealtimeUpdate {
  orderId: string;
  orderNumber: string;
  status: string;
  message: string;
  customerId: string;
  updatedAt: string;
}
