import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { 
  Plan, 
  Subscription, 
  SubscriptionAccess, 
  CheckoutSessionResponse, 
  PortalResponse 
} from '../models/subscription.model';

@Injectable({
  providedIn: 'root'
})
export class BillingService {
  private readonly API_URL = `${environment.apiUrl}/billing`;
  
  private subscriptionSignal = signal<Subscription | null>(null);
  private accessSignal = signal<SubscriptionAccess | null>(null);
  
  readonly subscription = this.subscriptionSignal.asReadonly();
  readonly access = this.accessSignal.asReadonly();
  readonly hasPremiumAccess = computed(() => this.accessSignal()?.hasAccess ?? false);

  constructor(private http: HttpClient) {}

  getPlans(): Observable<Plan[]> {
    return this.http.get<Plan[]>(`${this.API_URL}/plans`);
  }

  getSubscription(): Observable<Subscription> {
    return this.http.get<Subscription>(`${this.API_URL}/subscription`).pipe(
      tap(sub => this.subscriptionSignal.set(sub))
    );
  }

  checkAccess(): Observable<SubscriptionAccess> {
    return this.http.get<SubscriptionAccess>(`${this.API_URL}/access`).pipe(
      tap(access => this.accessSignal.set(access))
    );
  }

  createCheckoutSession(planCode: string): Observable<CheckoutSessionResponse> {
    return this.http.post<CheckoutSessionResponse>(`${this.API_URL}/checkout-session`, { planCode });
  }

  getCustomerPortal(): Observable<PortalResponse> {
    return this.http.get<PortalResponse>(`${this.API_URL}/portal`);
  }

  clearAccess(): void {
    this.subscriptionSignal.set(null);
    this.accessSignal.set(null);
  }
}
