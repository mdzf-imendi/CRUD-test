import { Component } from '@angular/core';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-refund',
  standalone: true,
  template: `
    <div class="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">Refund Policy</h1>
      
      <div class="prose prose-lg max-w-none">
        <p class="text-gray-600 mb-6">
          <strong>Last updated:</strong> January 2024
        </p>

        <div class="bg-green-50 border border-green-200 rounded-lg p-6 mb-8">
          <h2 class="text-xl font-semibold text-green-800 mb-2">14-Day Money-Back Guarantee</h2>
          <p class="text-green-700">
            We offer a full refund within {{ refundWindowDays }} days of your initial purchase, 
            no questions asked.
          </p>
        </div>

        <h2 class="text-xl font-semibold mt-8 mb-4">Eligibility</h2>
        <p class="text-gray-600 mb-4">
          To be eligible for a refund:
        </p>
        <ul class="list-disc pl-6 text-gray-600 mb-4">
          <li>Your refund request must be made within {{ refundWindowDays }} days of the original purchase date</li>
          <li>This must be your first subscription to {{ appName }}</li>
          <li>You must contact our support team to request the refund</li>
        </ul>

        <h2 class="text-xl font-semibold mt-8 mb-4">How to Request a Refund</h2>
        <p class="text-gray-600 mb-4">
          To request a refund, please contact our support team at refunds&#64;example.com 
          with your account email and purchase details. We will process your request 
          within 5-7 business days.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">Refund Processing</h2>
        <p class="text-gray-600 mb-4">
          Once approved, refunds will be credited to your original payment method. 
          The time it takes for the refund to appear depends on your financial institution, 
          typically 5-10 business days.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">Non-Refundable Situations</h2>
        <p class="text-gray-600 mb-4">
          Refunds are not available for:
        </p>
        <ul class="list-disc pl-6 text-gray-600 mb-4">
          <li>Requests made after the {{ refundWindowDays }}-day window</li>
          <li>Accounts that have been terminated for violating our Terms of Service</li>
          <li>Users who have previously received a refund</li>
        </ul>

        <h2 class="text-xl font-semibold mt-8 mb-4">Cancellation</h2>
        <p class="text-gray-600 mb-4">
          You can cancel your subscription at any time through your account settings. 
          Upon cancellation, you will retain access until the end of your current billing period. 
          No partial refunds are provided for unused time after the {{ refundWindowDays }}-day window.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">Contact Us</h2>
        <p class="text-gray-600 mb-4">
          If you have questions about our refund policy, please contact our support team 
          at support&#64;example.com.
        </p>
      </div>
    </div>
  `
})
export class RefundComponent {
  appName = environment.appName;
  refundWindowDays = 14;
}
