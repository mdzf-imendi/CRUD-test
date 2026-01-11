import { Component } from '@angular/core';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-privacy',
  standalone: true,
  template: `
    <div class="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">Privacy Policy</h1>
      
      <div class="prose prose-lg max-w-none">
        <p class="text-gray-600 mb-6">
          <strong>Last updated:</strong> January 2024
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">1. Information We Collect</h2>
        <p class="text-gray-600 mb-4">
          We collect information you provide directly to us, such as your email address, 
          name, and payment information when you create an account or subscribe to our service.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">2. How We Use Your Information</h2>
        <p class="text-gray-600 mb-4">
          We use the information we collect to:
        </p>
        <ul class="list-disc pl-6 text-gray-600 mb-4">
          <li>Provide, maintain, and improve our services</li>
          <li>Process transactions and send related information</li>
          <li>Send technical notices and support messages</li>
          <li>Respond to your comments and questions</li>
        </ul>

        <h2 class="text-xl font-semibold mt-8 mb-4">3. Information Sharing</h2>
        <p class="text-gray-600 mb-4">
          We do not sell, trade, or rent your personal information to third parties. 
          We may share information with service providers who assist us in operating 
          our business, such as payment processors.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">4. Data Security</h2>
        <p class="text-gray-600 mb-4">
          We implement appropriate technical and organizational measures to protect 
          your personal information against unauthorized access, alteration, disclosure, 
          or destruction.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">5. Cookies</h2>
        <p class="text-gray-600 mb-4">
          We use cookies and similar technologies to maintain your session and 
          improve your experience on our platform.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">6. Your Rights</h2>
        <p class="text-gray-600 mb-4">
          You have the right to access, correct, or delete your personal information. 
          You can update your account information through your account settings or 
          contact us for assistance.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">7. Data Retention</h2>
        <p class="text-gray-600 mb-4">
          We retain your information for as long as your account is active or as 
          needed to provide you services. We will delete your data upon request, 
          subject to legal retention requirements.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">8. Changes to This Policy</h2>
        <p class="text-gray-600 mb-4">
          We may update this privacy policy from time to time. We will notify you 
          of any changes by posting the new policy on this page.
        </p>

        <h2 class="text-xl font-semibold mt-8 mb-4">9. Contact Us</h2>
        <p class="text-gray-600 mb-4">
          If you have questions about this privacy policy, please contact us at 
          privacy&#64;example.com.
        </p>
      </div>
    </div>
  `
})
export class PrivacyComponent {
  appName = environment.appName;
}
