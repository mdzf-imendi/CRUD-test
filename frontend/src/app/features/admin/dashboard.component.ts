import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AdminService } from '../../core/services/admin.service';
import { DashboardMetrics } from '../../core/models/admin.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <div class="flex justify-between items-center mb-8">
        <h1 class="text-3xl font-bold text-gray-900">Admin Dashboard</h1>
      </div>

      @if (loading()) {
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
          @for (i of [1,2,3,4]; track i) {
            <div class="card card-body animate-pulse">
              <div class="h-4 bg-gray-200 rounded w-1/2 mb-2"></div>
              <div class="h-8 bg-gray-200 rounded w-3/4"></div>
            </div>
          }
        </div>
      } @else if (metrics()) {
        <!-- Metrics Cards -->
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
          <div class="card card-body">
            <p class="text-sm text-gray-600 mb-1">Total Users</p>
            <p class="text-3xl font-bold text-gray-900">{{ metrics()!.totalUsers | number }}</p>
            <p class="text-sm text-green-600 mt-2">
              +{{ metrics()!.newUsersThisMonth }} this month
            </p>
          </div>

          <div class="card card-body">
            <p class="text-sm text-gray-600 mb-1">Active Subscribers</p>
            <p class="text-3xl font-bold text-gray-900">{{ metrics()!.activeSubscribers | number }}</p>
            <p class="text-sm text-green-600 mt-2">
              +{{ metrics()!.newSubscribersThisMonth }} this month
            </p>
          </div>

          <div class="card card-body">
            <p class="text-sm text-gray-600 mb-1">Monthly Recurring Revenue</p>
            <p class="text-3xl font-bold text-gray-900">\${{ metrics()!.mrr | number:'1.2-2' }}</p>
          </div>

          <div class="card card-body">
            <p class="text-sm text-gray-600 mb-1">Total Products</p>
            <p class="text-3xl font-bold text-gray-900">{{ metrics()!.productCount | number }}</p>
          </div>
        </div>

        <!-- Quick Links -->
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
          <a routerLink="/admin/products" class="card card-body hover:shadow-lg transition-shadow">
            <div class="flex items-center gap-4">
              <span class="text-3xl">📦</span>
              <div>
                <p class="font-semibold text-gray-900">Manage Products</p>
                <p class="text-sm text-gray-600">Create, edit, delete products</p>
              </div>
            </div>
          </a>

          <a routerLink="/admin/users" class="card card-body hover:shadow-lg transition-shadow">
            <div class="flex items-center gap-4">
              <span class="text-3xl">👥</span>
              <div>
                <p class="font-semibold text-gray-900">Manage Users</p>
                <p class="text-sm text-gray-600">View users, assign roles</p>
              </div>
            </div>
          </a>

          <a routerLink="/admin/subscriptions" class="card card-body hover:shadow-lg transition-shadow">
            <div class="flex items-center gap-4">
              <span class="text-3xl">💳</span>
              <div>
                <p class="font-semibold text-gray-900">View Subscriptions</p>
                <p class="text-sm text-gray-600">Monitor subscription status</p>
              </div>
            </div>
          </a>

          <a routerLink="/admin/audit-logs" class="card card-body hover:shadow-lg transition-shadow">
            <div class="flex items-center gap-4">
              <span class="text-3xl">📋</span>
              <div>
                <p class="font-semibold text-gray-900">Audit Logs</p>
                <p class="text-sm text-gray-600">View system activity</p>
              </div>
            </div>
          </a>
        </div>
      }
    </div>
  `
})
export class DashboardComponent implements OnInit {
  private adminService = inject(AdminService);

  metrics = signal<DashboardMetrics | null>(null);
  loading = signal(true);

  ngOnInit(): void {
    this.adminService.getDashboardMetrics().subscribe({
      next: (m) => {
        this.metrics.set(m);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
