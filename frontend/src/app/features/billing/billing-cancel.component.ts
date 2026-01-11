import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-billing-cancel',
  standalone: true,
  imports: [RouterLink],
  template: `
    <div class="min-h-[80vh] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
      <div class="max-w-md w-full text-center">
        <div class="w-20 h-20 bg-gray-100 rounded-full flex items-center justify-center mx-auto mb-6">
          <span class="text-4xl">👋</span>
        </div>
        <h1 class="text-3xl font-bold text-gray-900 mb-4">No Problem!</h1>
        <p class="text-gray-600 mb-8">
          Your checkout was canceled. Feel free to browse our products or come back later when you're ready.
        </p>
        <div class="space-y-4">
          <a routerLink="/products" class="btn-primary block">
            Browse Products
          </a>
          <a routerLink="/pricing" class="btn-outline block">
            View Pricing
          </a>
        </div>
      </div>
    </div>
  `
})
export class BillingCancelComponent {}
