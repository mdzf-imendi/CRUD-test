import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth';

export const AdminGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated && (authService.hasRole('ADMIN') || authService.hasRole('SUPER_ADMIN'))) {
    return true;
  }

  return router.createUrlTree(['/']);
};
