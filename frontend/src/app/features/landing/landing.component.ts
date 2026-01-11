import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [RouterLink],
  template: `
    <!-- Hero Section -->
    <section class="bg-gradient-to-br from-primary-600 to-primary-800 text-white">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-24">
        <div class="text-center">
          <h1 class="text-4xl md:text-6xl font-bold mb-6">
            Find Your Next<br>
            <span class="text-primary-200">Winning Product</span>
          </h1>
          <p class="text-xl text-primary-100 mb-8 max-w-2xl mx-auto">
            Discover curated, data-backed product opportunities for your e-commerce business.
            Stop guessing, start selling.
          </p>
          <div class="flex flex-col sm:flex-row gap-4 justify-center">
            <a routerLink="/auth/register" class="btn-lg bg-white text-primary-600 hover:bg-primary-50 rounded-lg font-semibold">
              Start Free Trial
            </a>
            <a routerLink="/products" class="btn-lg border-2 border-white text-white hover:bg-white/10 rounded-lg font-semibold">
              Browse Products
            </a>
          </div>
        </div>
      </div>
    </section>

    <!-- Features Section -->
    <section class="py-20 bg-white">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="text-center mb-16">
          <h2 class="text-3xl font-bold text-gray-900 mb-4">Everything You Need to Succeed</h2>
          <p class="text-lg text-gray-600">Comprehensive product research at your fingertips</p>
        </div>

        <div class="grid md:grid-cols-3 gap-8">
          <div class="card card-body text-center">
            <div class="w-16 h-16 bg-primary-100 rounded-full flex items-center justify-center mx-auto mb-4">
              <span class="text-3xl">📊</span>
            </div>
            <h3 class="text-xl font-semibold mb-2">Data-Driven Insights</h3>
            <p class="text-gray-600">
              Each product comes with demand scores, competition analysis, and margin estimates.
            </p>
          </div>

          <div class="card card-body text-center">
            <div class="w-16 h-16 bg-primary-100 rounded-full flex items-center justify-center mx-auto mb-4">
              <span class="text-3xl">🌍</span>
            </div>
            <h3 class="text-xl font-semibold mb-2">Global Markets</h3>
            <p class="text-gray-600">
              Discover products trending in US, UK, EU, and other major e-commerce markets.
            </p>
          </div>

          <div class="card card-body text-center">
            <div class="w-16 h-16 bg-primary-100 rounded-full flex items-center justify-center mx-auto mb-4">
              <span class="text-3xl">🔗</span>
            </div>
            <h3 class="text-xl font-semibold mb-2">Supplier Links</h3>
            <p class="text-gray-600">
              Get direct links to reliable suppliers and source products instantly.
            </p>
          </div>
        </div>
      </div>
    </section>

    <!-- Platforms Section -->
    <section class="py-20 bg-gray-50">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="text-center mb-12">
          <h2 class="text-3xl font-bold text-gray-900 mb-4">Works With Your Platform</h2>
          <p class="text-lg text-gray-600">Products curated for major e-commerce platforms</p>
        </div>

        <div class="flex flex-wrap justify-center gap-8">
          <div class="flex items-center gap-2 bg-white px-6 py-3 rounded-lg shadow-sm">
            <span class="text-2xl">🛒</span>
            <span class="font-semibold">Shopify</span>
          </div>
          <div class="flex items-center gap-2 bg-white px-6 py-3 rounded-lg shadow-sm">
            <span class="text-2xl">📦</span>
            <span class="font-semibold">Amazon</span>
          </div>
          <div class="flex items-center gap-2 bg-white px-6 py-3 rounded-lg shadow-sm">
            <span class="text-2xl">🎨</span>
            <span class="font-semibold">Etsy</span>
          </div>
          <div class="flex items-center gap-2 bg-white px-6 py-3 rounded-lg shadow-sm">
            <span class="text-2xl">🛍️</span>
            <span class="font-semibold">eBay</span>
          </div>
        </div>
      </div>
    </section>

    <!-- CTA Section -->
    <section class="py-20 bg-primary-600 text-white">
      <div class="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 text-center">
        <h2 class="text-3xl font-bold mb-4">Ready to Find Your Winning Product?</h2>
        <p class="text-xl text-primary-100 mb-8">
          Join thousands of successful sellers. Start your journey today.
        </p>
        <a routerLink="/pricing" class="btn-lg bg-white text-primary-600 hover:bg-primary-50 rounded-lg font-semibold">
          View Pricing Plans
        </a>
      </div>
    </section>
  `
})
export class LandingComponent {
  appName = environment.appName;
}
