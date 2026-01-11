import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterLink],
  template: `
    <footer class="bg-gray-900 text-gray-400">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
        <div class="grid grid-cols-1 md:grid-cols-4 gap-8">
          <div>
            <div class="flex items-center gap-2 mb-4">
              <span class="text-2xl">🏆</span>
              <span class="font-bold text-xl text-white">{{ appName }}</span>
            </div>
            <p class="text-sm">
              Discover winning products and grow your e-commerce business with data-driven insights.
            </p>
          </div>

          <div>
            <h3 class="font-semibold text-white mb-4">Product</h3>
            <ul class="space-y-2 text-sm">
              <li><a routerLink="/products" class="hover:text-white">Browse Products</a></li>
              <li><a routerLink="/pricing" class="hover:text-white">Pricing</a></li>
            </ul>
          </div>

          <div>
            <h3 class="font-semibold text-white mb-4">Company</h3>
            <ul class="space-y-2 text-sm">
              <li><a routerLink="/terms" class="hover:text-white">Terms of Service</a></li>
              <li><a routerLink="/privacy" class="hover:text-white">Privacy Policy</a></li>
              <li><a routerLink="/refund" class="hover:text-white">Refund Policy</a></li>
            </ul>
          </div>

          <div>
            <h3 class="font-semibold text-white mb-4">Support</h3>
            <ul class="space-y-2 text-sm">
              <li><a href="mailto:support&#64;example.com" class="hover:text-white">Contact Support</a></li>
            </ul>
          </div>
        </div>

        <div class="border-t border-gray-800 mt-8 pt-8 text-sm text-center">
          <p>&copy; {{ currentYear }} {{ appName }}. All rights reserved.</p>
        </div>
      </div>
    </footer>
  `
})
export class FooterComponent {
  appName = environment.appName;
  currentYear = new Date().getFullYear();
}
