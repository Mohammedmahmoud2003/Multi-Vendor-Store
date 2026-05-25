export interface PaymentConfig {
  useMockPayments: boolean;
  currency: string;
  stripePublishableKey?: string | null;
  payPalClientId?: string | null;
  stripeEnabled: boolean;
  payPalEnabled: boolean;
}

export interface PaymentRecord {
  id: string;
  orderId: string;
  orderNumber: string;
  checkoutGroupId: string;
  paymentReference: string;
  amount: number;
  refundedAmount: number;
  currency: string;
  method: string;
  status: string;
  transactionId?: string | null;
  paidAt?: string | null;
  refundedAt?: string | null;
  failureReason?: string | null;
  createdAt: string;
}

export interface InitiatePaymentRequest {
  checkoutGroupId: string;
  provider: string;
  customerEmail?: string | null;
}

export interface StripePaymentIntentResponse {
  paymentIntentId: string;
  clientSecret: string;
  amount: number;
  currency: string;
  isMock: boolean;
}

export interface StripeCheckoutSessionResponse {
  sessionId: string;
  url: string;
  isMock: boolean;
}

export interface PayPalOrderResponse {
  payPalOrderId: string;
  approvalUrl?: string | null;
  amount: number;
  currency: string;
  isMock: boolean;
}

export interface ConfirmStripePaymentRequest {
  checkoutGroupId: string;
  paymentIntentId: string;
}

export interface CapturePayPalOrderRequest {
  checkoutGroupId: string;
  payPalOrderId: string;
}

export interface PaymentConfirmationResult {
  success: boolean;
  message: string;
  orderIds: string[];
  grandTotal: number;
}
