import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, ActivatedRoute } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="min-h-[80vh] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
      <div class="max-w-md w-full">
        <div class="text-center mb-8">
          <h1 class="text-3xl font-bold text-gray-900">Set New Password</h1>
          <p class="text-gray-600 mt-2">Enter your new password below</p>
        </div>

        <div class="card card-body">
          @if (error()) {
            <div class="bg-red-50 text-red-700 p-4 rounded-lg mb-6">
              {{ error() }}
            </div>
          }

          @if (success()) {
            <div class="bg-green-50 text-green-700 p-4 rounded-lg mb-6">
              Password reset successfully! 
              <a routerLink="/auth/login" class="underline">Sign in</a>
            </div>
          } @else {
            <form (ngSubmit)="onSubmit()" class="space-y-6">
              <div>
                <label for="password" class="label">New Password</label>
                <input
                  type="password"
                  id="password"
                  [(ngModel)]="password"
                  name="password"
                  class="input"
                  placeholder="••••••••"
                  required
                />
              </div>

              <div>
                <label for="confirmPassword" class="label">Confirm Password</label>
                <input
                  type="password"
                  id="confirmPassword"
                  [(ngModel)]="confirmPassword"
                  name="confirmPassword"
                  class="input"
                  placeholder="••••••••"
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
                Reset Password
              </button>
            </form>
          }
        </div>
      </div>
    </div>
  `
})
export class ResetPasswordComponent implements OnInit {
  private authService = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  token = '';
  password = '';
  confirmPassword = '';
  loading = signal(false);
  error = signal<string | null>(null);
  success = signal(false);

  ngOnInit(): void {
    this.token = this.route.snapshot.queryParams['token'] || '';
    if (!this.token) {
      this.error.set('Invalid or missing reset token');
    }
  }

  onSubmit(): void {
    if (!this.password || !this.confirmPassword) {
      this.error.set('Please fill in all fields');
      return;
    }

    if (this.password !== this.confirmPassword) {
      this.error.set('Passwords do not match');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.authService.resetPassword(this.token, this.password).subscribe({
      next: () => {
        this.loading.set(false);
        this.success.set(true);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.detail || 'Failed to reset password');
      }
    });
  }
}
