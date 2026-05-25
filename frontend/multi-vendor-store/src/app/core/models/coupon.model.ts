export interface ValidateCouponRequest {
  code: string;
  subTotal: number;
  sellerId?: string | null;
}

export interface CouponValidationResult {
  isValid: boolean;
  code: string;
  name: string;
  discountAmount: number;
  waivesShipping: boolean;
  message: string;
}
