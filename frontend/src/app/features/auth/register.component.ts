import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="min-h-[80vh] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
      <div class="max-w-md w-full">
        <div class="text-center mb-8">
          <h1 class="text-3xl font-bold text-gray-900">Create Account</h1>
          <p class="text-gray-600 mt-2">Start discovering winning products today</p>
        </div>

        <div class="card card-body">
          @if (error()) {
            <div class="bg-red-50 text-red-700 p-4 rounded-lg mb-6">
              {{ error() }}
            </div>
          }

          <form (ngSubmit)="onSubmit()" class="space-y-6">
            <div class="grid grid-cols-2 gap-4">
              <div>
                <label for="firstName" class="label">First Name</label>
                <input
                  type="text"
                  id="firstName"
                  [(ngModel)]="firstName"
                  name="firstName"
                  class="input"
                  placeholder="John"
                />
              </div>
              <div>
                <label for="lastName" class="label">Last Name</label>
                <input
                  type="text"
                  id="lastName"
                  [(ngModel)]="lastName"
                  name="lastName"
                  class="input"
                  placeholder="Doe"
                />
              </div>
            </div>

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

            <div>
              <label for="password" class="label">Password</label>
              <input
                type="password"
                id="password"
                [(ngModel)]="password"
                name="password"
                class="input"
                placeholder="••••••••"
                required
              />
              <p class="text-xs text-gray-500 mt-1">
                Min 8 characters with uppercase, lowercase, number, and special character
              </p>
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

            <div class="flex items-start gap-2">
              <input type="checkbox" [(ngModel)]="agreeTerms" name="agreeTerms" class="rounded border-gray-300 mt-1">
              <label class="text-sm text-gray-600">
                I agree to the 
                <a routerLink="/terms" class="text-primary-600 hover:underline">Terms of Service</a>
                and 
                <a routerLink="/privacy" class="text-primary-600 hover:underline">Privacy Policy</a>
              </label>
            </div>

            <button
              type="submit"
              [disabled]="loading() || !agreeTerms"
              class="btn-primary w-full"
            >
              @if (loading()) {
                <span class="animate-spin mr-2">⏳</span>
              }
              Create Account
            </button>
          </form>

          <p class="mt-6 text-center text-gray-600">
            Already have an account?
            <a routerLink="/auth/login" class="text-primary-600 hover:underline font-medium">
              Sign in
            </a>
          </p>
        </div>
      </div>
    </div>
  `
})
export class RegisterComponent {
  private authService = inject(AuthService);
  private router = inject(Router);

  firstName = '';
  lastName = '';
  email = '';
  password = '';
  confirmPassword = '';
  agreeTerms = false;
  loading = signal(false);
  error = signal<string | null>(null);

  onSubmit(): void {
    if (!this.email || !this.password) {
      this.error.set('Please fill in all required fields');
      return;
    }

    if (this.password !== this.confirmPassword) {
      this.error.set('Passwords do not match');
      return;
    }

    if (!this.agreeTerms) {
      this.error.set('You must agree to the terms and conditions');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.authService.register({
      email: this.email,
      password: this.password,
      firstName: this.firstName || undefined,
      lastName: this.lastName || undefined
    }).subscribe({
      next: () => {
        this.router.navigate(['/products']);
      },
      error: (err) => {
        this.loading.set(false);
        if (err.error?.errors) {
          const errors = Object.values(err.error.errors).flat();
          this.error.set(errors.join('. '));
        } else {
          this.error.set(err.error?.detail || 'Registration failed');
        }
      }
    });
  }
}
