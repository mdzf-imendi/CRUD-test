import { Component } from '@angular/core';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-terms',
  standalone: true,
  template: `
    <div class="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">Terms of Service</h1>
      
      <div class="prose prose-lg max-w-none">
        <p class="text-gray-600 mb-6">
          <strong>Last updated:</strong> January 2024
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">1. Acceptance of Terms</h2>
        <p class="text-gray-600 mb-4">
          By accessing and using {{ appName }}, you accept and agree to be bound by the terms 
          and provision of this agreement. If you do not agree to abide by these terms, 
          please do not use this service.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">2. Description of Service</h2>
        <p class="text-gray-600 mb-4">
          {{ appName }} provides a subscription-based platform for discovering curated 
          e-commerce product opportunities. The service includes product data, market insights, 
          and supplier information.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">3. User Accounts</h2>
        <p class="text-gray-600 mb-4">
          You are responsible for maintaining the confidentiality of your account credentials 
          and for all activities that occur under your account. You agree to notify us 
          immediately of any unauthorized use of your account.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">4. Subscription and Billing</h2>
        <p class="text-gray-600 mb-4">
          Subscriptions are billed in advance on a recurring basis according to your chosen 
          plan (monthly, quarterly, semi-annual, or annual). You authorize us to charge your 
          payment method for the subscription fees.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">5. Content and Data</h2>
        <p class="text-gray-600 mb-4">
          Product information provided through our service is for informational purposes only. 
          We make no guarantees regarding the accuracy, reliability, or profitability of any 
          product data. Users are responsible for conducting their own due diligence.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">6. Prohibited Uses</h2>
        <p class="text-gray-600 mb-4">
          You may not use the service to: redistribute or resell our data; scrape or 
          automate data collection; violate any laws; or interfere with the service's operation.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">7. Termination</h2>
        <p class="text-gray-600 mb-4">
          We reserve the right to terminate or suspend your account at any time for violations 
          of these terms. You may cancel your subscription at any time through your account settings.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">8. Limitation of Liability</h2>
        <p class="text-gray-600 mb-4">
          {{ appName }} shall not be liable for any indirect, incidental, special, 
          consequential, or punitive damages resulting from your use of the service.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">9. Changes to Terms</h2>
        <p class="text-gray-600 mb-4">
          We reserve the right to modify these terms at any time. Continued use of the 
          service after changes constitutes acceptance of the new terms.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">10. Contact</h2>
        <p class="text-gray-600 mb-4">
          For questions about these terms, please contact us at legal&#64;example.com.
        </p>
      </div>
    </div>
  `
})
export class TermsComponent {
  appName = environment.appName;
}
