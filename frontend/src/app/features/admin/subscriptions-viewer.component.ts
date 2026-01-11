import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService } from '../../core/services/admin.service';
import { AdminSubscription } from '../../core/models/admin.model';
import { PagedResult } from '../../core/models/common.model';

@Component({
  selector: 'app-subscriptions-viewer',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">Subscriptions</h1>

      @if (loading()) {
        <div class="card">
          <div class="p-4 space-y-4">
            @for (i of [1,2,3,4,5]; track i) {
              <div class="animate-pulse flex items-center gap-4">
                <div class="flex-1">
                  <div class="h-4 bg-gray-200 rounded w-1/4 mb-2"></div>
                  <div class="h-3 bg-gray-200 rounded w-1/6"></div>
                </div>
              </div>
            }
          </div>
        </div>
      } @else {
        <div class="card overflow-hidden">
          <table class="w-full">
            <thead class="bg-gray-50">
              <tr>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">User</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Plan</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Provider</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Period</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Created</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-gray-200">
              @for (sub of subscriptions().items; track sub.id) {
                <tr class="hover:bg-gray-50">
                  <td class="px-6 py-4 text-gray-900">{{ sub.userEmail }}</td>
                  <td class="px-6 py-4 capitalize">{{ sub.planCode }}</td>
                  <td class="px-6 py-4">
                    <span 
                      class="badge"
                      [class.badge-success]="sub.status === 'Active'"
                      [class.badge-warning]="sub.status === 'Trialing' || sub.status === 'PastDue'"
                      [class.badge-danger]="sub.status === 'Canceled'"
                    >
                      {{ sub.status }}
                    </span>
                    @if (sub.cancelAtPeriodEnd) {
                      <span class="badge-warning ml-1">Canceling</span>
                    }
                  </td>
                  <td class="px-6 py-4 text-gray-600">{{ sub.provider }}</td>
                  <td class="px-6 py-4 text-gray-600">
                    {{ sub.currentPeriodStart | date:'shortDate' }} - {{ sub.currentPeriodEnd | date:'shortDate' }}
                  </td>
                  <td class="px-6 py-4 text-gray-600">{{ sub.createdAt | date:'mediumDate' }}</td>
                </tr>
              }
            </tbody>
          </table>
        </div>

        @if (subscriptions().totalPages > 1) {
          <div class="flex justify-center gap-2 mt-6">
            <button
              (click)="goToPage(currentPage - 1)"
              [disabled]="!subscriptions().hasPreviousPage"
              class="btn-secondary"
            >
              Previous
            </button>
            <span class="flex items-center px-4 text-gray-600">
              Page {{ currentPage }} of {{ subscriptions().totalPages }}
            </span>
            <button
              (click)="goToPage(currentPage + 1)"
              [disabled]="!subscriptions().hasNextPage"
              class="btn-secondary"
            >
              Next
            </button>
          </div>
        }
      }
    </div>
  `
})
export class SubscriptionsViewerComponent implements OnInit {
  private adminService = inject(AdminService);

  subscriptions = signal<PagedResult<AdminSubscription>>({
    items: [],
    page: 1,
    pageSize: 20,
    totalCount: 0,
    totalPages: 0,
    hasPreviousPage: false,
    hasNextPage: false
  });
  loading = signal(true);
  currentPage = 1;

  ngOnInit(): void {
    this.loadSubscriptions();
  }

  loadSubscriptions(): void {
    this.loading.set(true);
    this.adminService.getSubscriptions({ page: this.currentPage, pageSize: 20 }).subscribe({
      next: (result) => {
        this.subscriptions.set(result);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  goToPage(page: number): void {
    this.currentPage = page;
    this.loadSubscriptions();
  }
}
