export interface DashboardMetrics {
  totalUsers: number;
  activeSubscribers: number;
  mrr: number;
  productCount: number;
  newUsersThisMonth: number;
  newSubscribersThisMonth: number;
}

export interface AdminUser {
  id: string;
  email: string;
  firstName?: string;
  lastName?: string;
  emailVerified: boolean;
  status: string;
  roles: string[];
  createdAt: Date;
  activeSubscription?: SubscriptionSummary;
}

export interface SubscriptionSummary {
  planCode: string;
  status: string;
  currentPeriodEnd: Date;
  cancelAtPeriodEnd: boolean;
}

export interface AdminSubscription {
  id: string;
  userId: string;
  userEmail: string;
  planCode: string;
  status: string;
  provider: string;
  currentPeriodStart: Date;
  currentPeriodEnd: Date;
  cancelAtPeriodEnd: boolean;
  createdAt: Date;
}

export interface AuditLog {
  id: string;
  actorUserId?: string;
  actorEmail?: string;
  action: string;
  entityType?: string;
  entityId?: string;
  metadata?: Record<string, unknown>;
  ipAddress?: string;
  createdAt: Date;
}
