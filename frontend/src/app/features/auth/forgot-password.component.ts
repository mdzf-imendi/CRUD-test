import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="min-h-[80vh] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
      <div class="max-w-md w-full">
        <div class="text-center mb-8">
          <h1 class="text-3xl font-bold text-gray-900">Reset Password</h1>
          <p class="text-gray-600 mt-2">Enter your email to receive a reset link</p>
        </div>

        <div class="card card-body">
          @if (success()) {
            <div class="bg-green-50 text-green-700 p-4 rounded-lg mb-6">
              If an account exists with that email, you will receive a password reset link.
            </div>
          }

          @if (error()) {
            <div class="bg-red-50 text-red-700 p-4 rounded-lg mb-6">
              {{ error() }}
            </div>
          }

          <form (ngSubmit)="onSubmit()" class="space-y-6">
            <div>
              <label for="email" class="label">Email</label>
              <input
                type="email"
                id="email"
                [(ngModel)]="email"
                name="email"
                class="input"
                placeholder="you@example.com"
                required
              />
            </div>

            <button
              type="submit"
              [disabled]="loading()"
              class="btn-primary w-full"
            >
              @if (loading()) {
                <span class="animate-spin mr-2">⏳</span>
              }
              Send Reset Link
            </button>
          </form>

          <p class="mt-6 text-center text-gray-600">
            Remember your password?
            <a routerLink="/auth/login" class="text-primary-600 hover:underline font-medium">
              Sign in
            </a>
          </p>
        </div>
      </div>
    </div>
  `
})
export class ForgotPasswordComponent {
  private authService = inject(AuthService);

  email = '';
  loading = signal(false);
  error = signal<string | null>(null);
  success = signal(false);

  onSubmit(): void {
    if (!this.email) {
      this.error.set('Please enter your email');
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.success.set(false);

    this.authService.forgotPassword(this.email).subscribe({
      next: () => {
        this.loading.set(false);
        this.success.set(true);
      },
      error: () => {
        this.loading.set(false);
        // Still show success to prevent email enumeration
        this.success.set(true);
      }
    });
  }
}
