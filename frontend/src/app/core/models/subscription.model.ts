export interface Subscription {
  id: string;
  planCode: string;
  status: string;
  provider: string;
  currentPeriodStart: Date;
  currentPeriodEnd: Date;
  cancelAtPeriodEnd: boolean;
  canceledAt?: Date;
  isTrialing: boolean;
  trialEnd?: Date;
  createdAt: Date;
}

export interface Plan {
  code: string;
  name: string;
  description: string;
  price: number;
  currency: string;
  durationMonths: number;
  discountPercent?: number;
}

export interface SubscriptionAccess {
  hasAccess: boolean;
  reason?: string;
  expiresAt?: Date;
}

export interface CheckoutSessionResponse {
  checkoutUrl: string;
  sessionId: string;
}

export interface PortalResponse {
  portalUrl: string;
}
