import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService } from '../../core/services/admin.service';
import { AuthService } from '../../core/services/auth.service';
import { AdminUser } from '../../core/models/admin.model';
import { PagedResult } from '../../core/models/common.model';

@Component({
  selector: 'app-users-manager',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">Manage Users</h1>

      <div class="card mb-6">
        <div class="card-body">
          <input
            type="text"
            [(ngModel)]="searchQuery"
            (input)="onSearch()"
            placeholder="Search users by email or name..."
            class="input max-w-md"
          />
        </div>
      </div>

      @if (loading()) {
        <div class="card">
          <div class="p-4 space-y-4">
            @for (i of [1,2,3,4,5]; track i) {
              <div class="animate-pulse flex items-center gap-4">
                <div class="w-10 h-10 bg-gray-200 rounded-full"></div>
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
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Roles</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Subscription</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Joined</th>
                <th class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase">Actions</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-gray-200">
              @for (user of users().items; track user.id) {
                <tr class="hover:bg-gray-50">
                  <td class="px-6 py-4">
                    <div class="flex items-center gap-3">
                      <div class="w-10 h-10 bg-primary-100 rounded-full flex items-center justify-center">
                        <span class="text-primary-700 font-medium">
                          {{ getUserInitials(user) }}
                        </span>
                      </div>
                      <div>
                        <p class="font-medium text-gray-900">{{ user.email }}</p>
                        @if (user.firstName || user.lastName) {
                          <p class="text-sm text-gray-600">{{ user.firstName }} {{ user.lastName }}</p>
                        }
                      </div>
                    </div>
                  </td>
                  <td class="px-6 py-4">
                    <select
                      [ngModel]="user.status"
                      (ngModelChange)="updateStatus(user.id, $event)"
                      class="input py-1 text-sm"
                    >
                      <option value="Active">Active</option>
                      <option value="Inactive">Inactive</option>
                      <option value="Suspended">Suspended</option>
                      <option value="PendingVerification">Pending</option>
                    </select>
                  </td>
                  <td class="px-6 py-4">
                    <div class="flex flex-wrap gap-1">
                      @for (role of user.roles; track role) {
                        <span class="badge badge-primary">{{ role }}</span>
                      }
                    </div>
                    @if (authService.isSuperAdmin()) {
                      <button
                        (click)="openRoleModal(user)"
                        class="text-xs text-primary-600 hover:underline mt-1"
                      >
                        Edit roles
                      </button>
                    }
                  </td>
                  <td class="px-6 py-4">
                    @if (user.activeSubscription) {
                      <span 
                        class="badge"
                        [class.badge-success]="user.activeSubscription.status === 'Active'"
                        [class.badge-warning]="user.activeSubscription.status !== 'Active'"
                      >
                        {{ user.activeSubscription.planCode }} - {{ user.activeSubscription.status }}
                      </span>
                    } @else {
                      <span class="text-gray-500 text-sm">None</span>
                    }
                  </td>
                  <td class="px-6 py-4 text-gray-600">{{ user.createdAt | date:'mediumDate' }}</td>
                  <td class="px-6 py-4 text-right">
                    @if (!user.emailVerified) {
                      <span class="badge-warning">Unverified</span>
                    }
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>

        @if (users().totalPages > 1) {
          <div class="flex justify-center gap-2 mt-6">
            <button
              (click)="goToPage(currentPage - 1)"
              [disabled]="!users().hasPreviousPage"
              class="btn-secondary"
            >
              Previous
            </button>
            <span class="flex items-center px-4 text-gray-600">
              Page {{ currentPage }} of {{ users().totalPages }}
            </span>
            <button
              (click)="goToPage(currentPage + 1)"
              [disabled]="!users().hasNextPage"
              class="btn-secondary"
            >
              Next
            </button>
          </div>
        }
      }

      <!-- Role Modal -->
      @if (selectedUser()) {
        <div class="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
          <div class="bg-white rounded-xl p-6 max-w-md w-full mx-4">
            <h3 class="text-lg font-semibold mb-4">Edit Roles for {{ selectedUser()!.email }}</h3>
            <div class="space-y-2 mb-6">
              @for (role of availableRoles; track role) {
                <label class="flex items-center gap-3">
                  <input
                    type="checkbox"
                    [checked]="selectedRoles.includes(role)"
                    (change)="toggleRole(role)"
                    class="rounded border-gray-300"
                  />
                  <span>{{ role }}</span>
                </label>
              }
            </div>
            <div class="flex justify-end gap-4">
              <button (click)="selectedUser.set(null)" class="btn-secondary">Cancel</button>
              <button (click)="saveRoles()" class="btn-primary">Save</button>
            </div>
          </div>
        </div>
      }
    </div>
  `
})
export class UsersManagerComponent implements OnInit {
  private adminService = inject(AdminService);
  authService = inject(AuthService);

  users = signal<PagedResult<AdminUser>>({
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
  searchQuery = '';

  selectedUser = signal<AdminUser | null>(null);
  selectedRoles: string[] = [];
  availableRoles = ['User', 'Support', 'Admin', 'SuperAdmin'];

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading.set(true);
    this.adminService.getUsers({ page: this.currentPage, pageSize: 20 }, this.searchQuery).subscribe({
      next: (result) => {
        this.users.set(result);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  onSearch(): void {
    this.currentPage = 1;
    this.loadUsers();
  }

  goToPage(page: number): void {
    this.currentPage = page;
    this.loadUsers();
  }

  getUserInitials(user: AdminUser): string {
    if (user.firstName && user.lastName) {
      return `${user.firstName[0]}${user.lastName[0]}`.toUpperCase();
    }
    return user.email[0].toUpperCase();
  }

  updateStatus(userId: string, status: string): void {
    this.adminService.updateUserStatus(userId, status).subscribe();
  }

  openRoleModal(user: AdminUser): void {
    this.selectedUser.set(user);
    this.selectedRoles = [...user.roles];
  }

  toggleRole(role: string): void {
    if (this.selectedRoles.includes(role)) {
      this.selectedRoles = this.selectedRoles.filter(r => r !== role);
    } else {
      this.selectedRoles.push(role);
    }
  }

  saveRoles(): void {
    const user = this.selectedUser();
    if (!user || this.selectedRoles.length === 0) return;

    this.adminService.updateUserRoles(user.id, this.selectedRoles).subscribe({
      next: () => {
        this.selectedUser.set(null);
        this.loadUsers();
      }
    });
  }
}
