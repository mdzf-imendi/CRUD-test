import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BillingService } from '../../core/services/billing.service';
import { AuthService } from '../../core/services/auth.service';
import { Plan } from '../../core/models/subscription.model';

@Component({
  selector: 'app-pricing',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="py-20 bg-gray-50">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="text-center mb-16">
          <h1 class="text-4xl font-bold text-gray-900 mb-4">Simple, Transparent Pricing</h1>
          <p class="text-xl text-gray-600">Choose the plan that fits your business</p>
        </div>

        @if (loading()) {
          <div class="text-center py-12">
            <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600 mx-auto"></div>
          </div>
        } @else {
          <div class="grid md:grid-cols-2 lg:grid-cols-4 gap-8">
            @for (plan of plans(); track plan.code) {
              <div class="card relative" [class.ring-2]="plan.code === 'annual'" [class.ring-primary-500]="plan.code === 'annual'">
                @if (plan.code === 'annual') {
                  <div class="absolute -top-3 left-1/2 transform -translate-x-1/2">
                    <span class="bg-primary-500 text-white text-sm font-semibold px-3 py-1 rounded-full">
                      Most Popular
                    </span>
                  </div>
                }
                
                <div class="card-body text-center">
                  <h3 class="text-xl font-bold text-gray-900 mb-2">{{ plan.name }}</h3>
                  <p class="text-gray-600 mb-4 text-sm">{{ plan.description }}</p>
                  
                  <div class="mb-6">
                    <span class="text-4xl font-bold text-gray-900">\${{ plan.price }}</span>
                    <span class="text-gray-600">
                      / {{ plan.durationMonths === 1 ? 'month' : plan.durationMonths + ' months' }}
                    </span>
                  </div>

                  @if (plan.discountPercent) {
                    <p class="text-green-600 text-sm mb-4">
                      Save {{ plan.discountPercent }}% compared to monthly
                    </p>
                  }

                  <ul class="text-left space-y-3 mb-6">
                    <li class="flex items-center gap-2 text-gray-600">
                      <svg class="w-5 h-5 text-green-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                      </svg>
                      Full product access
                    </li>
                    <li class="flex items-center gap-2 text-gray-600">
                      <svg class="w-5 h-5 text-green-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                      </svg>
                      Supplier links
                    </li>
                    <li class="flex items-center gap-2 text-gray-600">
                      <svg class="w-5 h-5 text-green-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                      </svg>
                      Save favorites
                    </li>
                    <li class="flex items-center gap-2 text-gray-600">
                      <svg class="w-5 h-5 text-green-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                      </svg>
                      Personal notes
                    </li>
                  </ul>

                  @if (authService.isAuthenticated()) {
                    <button 
                      (click)="subscribe(plan.code)"
                      [disabled]="subscribing()"
                      class="btn-primary w-full"
                      [class.btn-outline]="plan.code !== 'annual'"
                      [class.bg-primary-600]="plan.code === 'annual'">
                      {{ subscribing() ? 'Processing...' : 'Subscribe Now' }}
                    </button>
                  } @else {
                    <a routerLink="/auth/register" class="btn-primary w-full block text-center"
                       [class.btn-outline]="plan.code !== 'annual'"
                       [class.bg-primary-600]="plan.code === 'annual'">
                      Get Started
                    </a>
                  }
                </div>
              </div>
            }
          </div>
        }

        <div class="mt-16 text-center">
          <p class="text-gray-600">
            All plans include a 14-day money-back guarantee.
            <a routerLink="/refund" class="text-primary-600 hover:underline">Learn more</a>
          </p>
        </div>
      </div>
    </div>
  `
})
export class PricingComponent implements OnInit {
  private billingService = inject(BillingService);
  authService = inject(AuthService);

  plans = signal<Plan[]>([]);
  loading = signal(true);
  subscribing = signal(false);

  ngOnInit(): void {
    this.loadPlans();
  }

  loadPlans(): void {
    this.billingService.getPlans().subscribe({
      next: (plans) => {
        this.plans.set(plans);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  subscribe(planCode: string): void {
    this.subscribing.set(true);
    this.billingService.createCheckoutSession(planCode).subscribe({
      next: (response) => {
        window.location.href = response.checkoutUrl;
      },
      error: () => this.subscribing.set(false)
    });
  }
}
