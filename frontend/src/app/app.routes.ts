import { Routes } from '@angular/router';
import { authGuard, adminGuard, guestGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  // Public routes
  {
    path: '',
    loadComponent: () => import('./features/landing/landing.component').then(m => m.LandingComponent)
  },
  {
    path: 'pricing',
    loadComponent: () => import('./features/landing/pricing.component').then(m => m.PricingComponent)
  },
  {
    path: 'terms',
    loadComponent: () => import('./features/landing/terms.component').then(m => m.TermsComponent)
  },
  {
    path: 'privacy',
    loadComponent: () => import('./features/landing/privacy.component').then(m => m.PrivacyComponent)
  },
  {
    path: 'refund',
    loadComponent: () => import('./features/landing/refund.component').then(m => m.RefundComponent)
  },

  // Auth routes
  {
    path: 'auth',
    canActivate: [guestGuard],
    children: [
      {
        path: 'login',
        loadComponent: () => import('./features/auth/login.component').then(m => m.LoginComponent)
      },
      {
        path: 'register',
        loadComponent: () => import('./features/auth/register.component').then(m => m.RegisterComponent)
      },
      {
        path: 'forgot-password',
        loadComponent: () => import('./features/auth/forgot-password.component').then(m => m.ForgotPasswordComponent)
      },
      {
        path: 'reset-password',
        loadComponent: () => import('./features/auth/reset-password.component').then(m => m.ResetPasswordComponent)
      },
      {
        path: 'verify-email',
        loadComponent: () => import('./features/auth/verify-email.component').then(m => m.VerifyEmailComponent)
      }
    ]
  },

  // App routes (authenticated)
  {
    path: 'products',
    loadComponent: () => import('./features/products/product-list.component').then(m => m.ProductListComponent)
  },
  {
    path: 'products/:id',
    loadComponent: () => import('./features/products/product-detail.component').then(m => m.ProductDetailComponent)
  },
  {
    path: 'favorites',
    canActivate: [authGuard],
    loadComponent: () => import('./features/products/favorites.component').then(m => m.FavoritesComponent)
  },
  {
    path: 'account',
    canActivate: [authGuard],
    loadComponent: () => import('./features/auth/account.component').then(m => m.AccountComponent)
  },
  {
    path: 'billing',
    canActivate: [authGuard],
    loadComponent: () => import('./features/billing/billing.component').then(m => m.BillingComponent)
  },
  {
    path: 'billing/success',
    canActivate: [authGuard],
    loadComponent: () => import('./features/billing/billing-success.component').then(m => m.BillingSuccessComponent)
  },
  {
    path: 'billing/cancel',
    canActivate: [authGuard],
    loadComponent: () => import('./features/billing/billing-cancel.component').then(m => m.BillingCancelComponent)
  },

  // Admin routes
  {
    path: 'admin',
    canActivate: [adminGuard],
    children: [
      {
        path: '',
        loadComponent: () => import('./features/admin/dashboard.component').then(m => m.DashboardComponent)
      },
      {
        path: 'products',
        loadComponent: () => import('./features/admin/products-manager.component').then(m => m.ProductsManagerComponent)
      },
      {
        path: 'products/new',
        loadComponent: () => import('./features/admin/product-form.component').then(m => m.ProductFormComponent)
      },
      {
        path: 'products/:id/edit',
        loadComponent: () => import('./features/admin/product-form.component').then(m => m.ProductFormComponent)
      },
      {
        path: 'users',
        loadComponent: () => import('./features/admin/users-manager.component').then(m => m.UsersManagerComponent)
      },
      {
        path: 'subscriptions',
        loadComponent: () => import('./features/admin/subscriptions-viewer.component').then(m => m.SubscriptionsViewerComponent)
      },
      {
        path: 'audit-logs',
        loadComponent: () => import('./features/admin/audit-logs.component').then(m => m.AuditLogsComponent)
      }
    ]
  },

  // Fallback
  {
    path: '**',
    redirectTo: ''
  }
];
