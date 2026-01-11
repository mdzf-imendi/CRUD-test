import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-verify-email',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="min-h-[80vh] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
      <div class="max-w-md w-full text-center">
        @if (loading()) {
          <div class="animate-spin rounded-full h-16 w-16 border-b-2 border-primary-600 mx-auto mb-6"></div>
          <h1 class="text-2xl font-bold text-gray-900 mb-2">Verifying Email...</h1>
          <p class="text-gray-600">Please wait while we verify your email address.</p>
        } @else if (success()) {
          <div class="w-16 h-16 bg-green-100 rounded-full flex items-center justify-center mx-auto mb-6">
            <span class="text-3xl">✓</span>
          </div>
          <h1 class="text-2xl font-bold text-gray-900 mb-2">Email Verified!</h1>
          <p class="text-gray-600 mb-6">Your email has been verified successfully.</p>
          <a routerLink="/products" class="btn-primary">Browse Products</a>
        } @else {
          <div class="w-16 h-16 bg-red-100 rounded-full flex items-center justify-center mx-auto mb-6">
            <span class="text-3xl">✕</span>
          </div>
          <h1 class="text-2xl font-bold text-gray-900 mb-2">Verification Failed</h1>
          <p class="text-gray-600 mb-6">{{ error() }}</p>
          <a routerLink="/auth/login" class="btn-primary">Back to Login</a>
        }
      </div>
    </div>
  `
})
export class VerifyEmailComponent implements OnInit {
  private authService = inject(AuthService);
  private route = inject(ActivatedRoute);

  loading = signal(true);
  success = signal(false);
  error = signal<string | null>(null);

  ngOnInit(): void {
    const token = this.route.snapshot.queryParams['token'];
    if (!token) {
      this.loading.set(false);
      this.error.set('Invalid or missing verification token');
      return;
    }

    this.authService.verifyEmail(token).subscribe({
      next: () => {
        this.loading.set(false);
        this.success.set(true);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.detail || 'Failed to verify email');
      }
    });
  }
}
