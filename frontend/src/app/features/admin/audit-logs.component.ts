import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService } from '../../core/services/admin.service';
import { AuditLog } from '../../core/models/admin.model';
import { PagedResult } from '../../core/models/common.model';

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">Audit Logs</h1>

      @if (loading()) {
        <div class="card">
          <div class="p-4 space-y-4">
            @for (i of [1,2,3,4,5]; track i) {
              <div class="animate-pulse flex items-center gap-4">
                <div class="flex-1">
                  <div class="h-4 bg-gray-200 rounded w-1/2 mb-2"></div>
                  <div class="h-3 bg-gray-200 rounded w-1/4"></div>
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
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Time</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Actor</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Action</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Entity</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Details</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-gray-200">
              @for (log of logs().items; track log.id) {
                <tr class="hover:bg-gray-50">
                  <td class="px-6 py-4 text-gray-600 text-sm">
                    {{ log.createdAt | date:'short' }}
                  </td>
                  <td class="px-6 py-4 text-gray-900">
                    {{ log.actorEmail || 'System' }}
                  </td>
                  <td class="px-6 py-4">
                    <span class="badge badge-primary">{{ log.action }}</span>
                  </td>
                  <td class="px-6 py-4 text-gray-600">
                    @if (log.entityType) {
                      {{ log.entityType }}
                      @if (log.entityId) {
                        <span class="text-xs text-gray-400">#{{ log.entityId | slice:0:8 }}</span>
                      }
                    } @else {
                      -
                    }
                  </td>
                  <td class="px-6 py-4">
                    @if (log.metadata) {
                      <button 
                        (click)="showDetails(log)"
                        class="text-primary-600 hover:underline text-sm"
                      >
                        View details
                      </button>
                    } @else {
                      <span class="text-gray-400">-</span>
                    }
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>

        @if (logs().totalPages > 1) {
          <div class="flex justify-center gap-2 mt-6">
            <button
              (click)="goToPage(currentPage - 1)"
              [disabled]="!logs().hasPreviousPage"
              class="btn-secondary"
            >
              Previous
            </button>
            <span class="flex items-center px-4 text-gray-600">
              Page {{ currentPage }} of {{ logs().totalPages }}
            </span>
            <button
              (click)="goToPage(currentPage + 1)"
              [disabled]="!logs().hasNextPage"
              class="btn-secondary"
            >
              Next
            </button>
          </div>
        }
      }

      <!-- Details Modal -->
      @if (selectedLog()) {
        <div class="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
          <div class="bg-white rounded-xl p-6 max-w-lg w-full mx-4">
            <h3 class="text-lg font-semibold mb-4">Log Details</h3>
            <pre class="bg-gray-100 p-4 rounded-lg overflow-auto max-h-96 text-sm">{{ selectedLog()!.metadata | json }}</pre>
            <div class="flex justify-end mt-4">
              <button (click)="selectedLog.set(null)" class="btn-secondary">Close</button>
            </div>
          </div>
        </div>
      }
    </div>
  `
})
export class AuditLogsComponent implements OnInit {
  private adminService = inject(AdminService);

  logs = signal<PagedResult<AuditLog>>({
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
  selectedLog = signal<AuditLog | null>(null);

  ngOnInit(): void {
    this.loadLogs();
  }

  loadLogs(): void {
    this.loading.set(true);
    this.adminService.getAuditLogs({ page: this.currentPage, pageSize: 20 }).subscribe({
      next: (result) => {
        this.logs.set(result);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  goToPage(page: number): void {
    this.currentPage = page;
    this.loadLogs();
  }

  showDetails(log: AuditLog): void {
    this.selectedLog.set(log);
  }
}
