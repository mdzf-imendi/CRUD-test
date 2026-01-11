import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-account',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="max-w-2xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">Account Settings</h1>

      <div class="card">
        <div class="card-header">
          <h2 class="text-lg font-semibold">Profile Information</h2>
        </div>
        <div class="card-body">
          @if (success()) {
            <div class="bg-green-50 text-green-700 p-4 rounded-lg mb-6">
              Profile updated successfully!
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
                [value]="authService.currentUser()?.email"
                class="input bg-gray-100"
                disabled
              />
              <p class="text-xs text-gray-500 mt-1">Email cannot be changed</p>
            </div>

            <div class="grid grid-cols-2 gap-4">
              <div>
                <label for="firstName" class="label">First Name</label>
                <input
                  type="text"
                  id="firstName"
                  [(ngModel)]="firstName"
                  name="firstName"
                  class="input"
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
                />
              </div>
            </div>

            <div class="flex justify-end">
              <button
                type="submit"
                [disabled]="loading()"
                class="btn-primary"
              >
                @if (loading()) {
                  <span class="animate-spin mr-2">⏳</span>
                }
                Save Changes
              </button>
            </div>
          </form>
        </div>
      </div>

      <div class="card mt-8">
        <div class="card-header">
          <h2 class="text-lg font-semibold">Account Status</h2>
        </div>
        <div class="card-body">
          <div class="flex items-center gap-4">
            <span class="text-gray-600">Email Verified:</span>
            @if (authService.currentUser()?.emailVerified) {
              <span class="badge-success">Verified</span>
            } @else {
              <span class="badge-warning">Not Verified</span>
            }
          </div>
          <div class="flex items-center gap-4 mt-4">
            <span class="text-gray-600">Account Status:</span>
            <span class="badge-primary">{{ authService.currentUser()?.status }}</span>
          </div>
        </div>
      </div>
    </div>
  `
})
export class AccountComponent implements OnInit {
  authService = inject(AuthService);

  firstName = '';
  lastName = '';
  loading = signal(false);
  error = signal<string | null>(null);
  success = signal(false);

  ngOnInit(): void {
    const user = this.authService.currentUser();
    if (user) {
      this.firstName = user.firstName || '';
      this.lastName = user.lastName || '';
    }
  }

  onSubmit(): void {
    this.loading.set(true);
    this.error.set(null);
    this.success.set(false);

    this.authService.updateProfile({
      firstName: this.firstName || undefined,
      lastName: this.lastName || undefined
    }).subscribe({
      next: () => {
        this.loading.set(false);
        this.success.set(true);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.detail || 'Failed to update profile');
      }
    });
  }
}
