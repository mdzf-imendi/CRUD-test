import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BillingService } from '../../core/services/billing.service';
import { Subscription } from '../../core/models/subscription.model';

@Component({
  selector: 'app-billing',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="max-w-2xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">Billing & Subscription</h1>

      @if (loading()) {
        <div class="card card-body animate-pulse">
          <div class="h-6 bg-gray-200 rounded w-1/2 mb-4"></div>
          <div class="h-4 bg-gray-200 rounded w-1/3"></div>
        </div>
      } @else if (subscription()) {
        <div class="card">
          <div class="card-header flex justify-between items-center">
            <h2 class="text-lg font-semibold">Current Subscription</h2>
            <span 
              class="badge"
              [class.badge-success]="subscription()!.status === 'Active'"
              [class.badge-warning]="subscription()!.status === 'Trialing'"
              [class.badge-danger]="subscription()!.status === 'Canceled'"
            >
              {{ subscription()!.status }}
            </span>
          </div>
          <div class="card-body space-y-4">
            <div class="flex justify-between">
              <span class="text-gray-600">Plan</span>
              <span class="font-medium capitalize">{{ subscription()!.planCode }}</span>
            </div>
            <div class="flex justify-between">
              <span class="text-gray-600">Current Period</span>
              <span class="font-medium">
                {{ subscription()!.currentPeriodStart | date:'mediumDate' }} - 
                {{ subscription()!.currentPeriodEnd | date:'mediumDate' }}
              </span>
            </div>
            @if (subscription()!.cancelAtPeriodEnd) {
              <div class="bg-yellow-50 text-yellow-800 p-4 rounded-lg">
                Your subscription will cancel at the end of the current period.
              </div>
            }

            <div class="pt-4 flex gap-4">
              <button (click)="openPortal()" [disabled]="openingPortal()" class="btn-primary">
                {{ openingPortal() ? 'Opening...' : 'Manage Subscription' }}
              </button>
              <a routerLink="/pricing" class="btn-outline">Change Plan</a>
            </div>
          </div>
        </div>
      } @else {
        <div class="card card-body text-center">
          <span class="text-4xl mb-4 block">📋</span>
          <h2 class="text-xl font-semibold text-gray-900 mb-2">No Active Subscription</h2>
          <p class="text-gray-600 mb-6">
            Subscribe to unlock full access to all winning products.
          </p>
          <a routerLink="/pricing" class="btn-primary">View Plans</a>
        </div>
      }

      <div class="card mt-8">
        <div class="card-header">
          <h2 class="text-lg font-semibold">Need Help?</h2>
        </div>
        <div class="card-body">
          <p class="text-gray-600 mb-4">
            If you have questions about your billing or subscription, please contact our support team.
          </p>
          <a href="mailto:support&#64;example.com" class="text-primary-600 hover:underline">
            support&#64;example.com
          </a>
        </div>
      </div>
    </div>
  `
})
export class BillingComponent implements OnInit {
  private billingService = inject(BillingService);

  subscription = signal<Subscription | null>(null);
  loading = signal(true);
  openingPortal = signal(false);

  ngOnInit(): void {
    this.loadSubscription();
  }

  loadSubscription(): void {
    this.billingService.getSubscription().subscribe({
      next: (sub) => {
        this.subscription.set(sub);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  openPortal(): void {
    this.openingPortal.set(true);
    this.billingService.getCustomerPortal().subscribe({
      next: (response) => {
        window.location.href = response.portalUrl;
      },
      error: () => this.openingPortal.set(false)
    });
  }
}
