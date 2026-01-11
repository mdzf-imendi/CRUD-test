import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-billing-success',
  standalone: true,
  imports: [RouterLink],
  template: `
    <div class="min-h-[80vh] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
      <div class="max-w-md w-full text-center">
        <div class="w-20 h-20 bg-green-100 rounded-full flex items-center justify-center mx-auto mb-6">
          <span class="text-4xl">🎉</span>
        </div>
        <h1 class="text-3xl font-bold text-gray-900 mb-4">Welcome Aboard!</h1>
        <p class="text-gray-600 mb-8">
          Your subscription is now active. Start discovering winning products today!
        </p>
        <div class="space-y-4">
          <a routerLink="/products" class="btn-primary block">
            Browse Products
          </a>
          <a routerLink="/billing" class="btn-outline block">
            View Subscription
          </a>
        </div>
      </div>
    </div>
  `
})
export class BillingSuccessComponent {}
