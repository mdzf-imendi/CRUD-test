import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { 
  DashboardMetrics, 
  AdminUser, 
  AdminSubscription, 
  AuditLog 
} from '../models/admin.model';
import { PagedResult, PaginationParams } from '../models/common.model';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private readonly API_URL = `${environment.apiUrl}/admin`;

  constructor(private http: HttpClient) {}

  getDashboardMetrics(): Observable<DashboardMetrics> {
    return this.http.get<DashboardMetrics>(`${this.API_URL}/dashboard`);
  }

  getUsers(
    pagination: PaginationParams = { page: 1, pageSize: 20 },
    search?: string
  ): Observable<PagedResult<AdminUser>> {
    let params = new HttpParams()
      .set('page', pagination.page.toString())
      .set('pageSize', pagination.pageSize.toString());

    if (search) {
      params = params.set('search', search);
    }

    return this.http.get<PagedResult<AdminUser>>(`${this.API_URL}/users`, { params });
  }

  updateUserStatus(userId: string, status: string): Observable<void> {
    return this.http.patch<void>(`${this.API_URL}/users/${userId}/status`, { status });
  }

  updateUserRoles(userId: string, roles: string[]): Observable<void> {
    return this.http.patch<void>(`${this.API_URL}/users/${userId}/roles`, { roles });
  }

  getSubscriptions(
    pagination: PaginationParams = { page: 1, pageSize: 20 }
  ): Observable<PagedResult<AdminSubscription>> {
    const params = new HttpParams()
      .set('page', pagination.page.toString())
      .set('pageSize', pagination.pageSize.toString());

    return this.http.get<PagedResult<AdminSubscription>>(`${this.API_URL}/subscriptions`, { params });
  }

  getAuditLogs(
    pagination: PaginationParams = { page: 1, pageSize: 20 },
    filters: { action?: string; entityType?: string; actorUserId?: string } = {}
  ): Observable<PagedResult<AuditLog>> {
    let params = new HttpParams()
      .set('page', pagination.page.toString())
      .set('pageSize', pagination.pageSize.toString());

    if (filters.action) params = params.set('action', filters.action);
    if (filters.entityType) params = params.set('entityType', filters.entityType);
    if (filters.actorUserId) params = params.set('actorUserId', filters.actorUserId);

    return this.http.get<PagedResult<AuditLog>>(`${this.API_URL}/audit-logs`, { params });
  }
}
