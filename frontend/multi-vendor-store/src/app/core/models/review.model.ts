export interface Review {
  id: string;
  productId: string;
  productName: string;
  rating: number;
  title?: string | null;
  comment: string;
  isApproved: boolean;
  isVerifiedPurchase: boolean;
  reviewerName: string;
  createdAt: string;
}

export interface CreateReviewRequest {
  productId: string;
  orderId?: string;
  rating: number;
  title?: string;
  comment: string;
}

export interface UpdateReviewRequest {
  rating: number;
  title?: string;
  comment: string;
}
