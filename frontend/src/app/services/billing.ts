import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class BillingService {
  private apiUrl = 'http://localhost:5000/api/billing';

  constructor(private http: HttpClient) {}

  getPlans() {
    return this.http.get<any[]>(`${this.apiUrl}/plans`);
  }

  createCheckoutSession(planId: string) {
    return this.http.post<{ url: string }>(`${this.apiUrl}/checkout`, { planId });
  }

  mockWebhook(userId: string, planId: string) {
    return this.http.post(`${this.apiUrl}/webhooks/mock`, { userId, planId });
  }
}
