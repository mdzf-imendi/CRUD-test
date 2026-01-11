import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  template: `
    <nav class="bg-white shadow-sm border-b border-gray-200">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex justify-between h-16">
          <div class="flex items-center">
            <a routerLink="/" class="flex items-center gap-2">
              <span class="text-2xl">🏆</span>
              <span class="font-bold text-xl text-gray-900">{{ appName }}</span>
            </a>
            
            <div class="hidden md:flex items-center ml-10 gap-6">
              <a routerLink="/products" routerLinkActive="text-primary-600" 
                 class="text-gray-600 hover:text-gray-900 font-medium">
                Products
              </a>
              <a routerLink="/pricing" routerLinkActive="text-primary-600"
                 class="text-gray-600 hover:text-gray-900 font-medium">
                Pricing
              </a>
              @if (authService.isAuthenticated()) {
                <a routerLink="/favorites" routerLinkActive="text-primary-600"
                   class="text-gray-600 hover:text-gray-900 font-medium">
                  Favorites
                </a>
              }
            </div>
          </div>

          <div class="flex items-center gap-4">
            @if (authService.isAuthenticated()) {
              @if (authService.isAdmin()) {
                <a routerLink="/admin" routerLinkActive="text-primary-600"
                   class="text-gray-600 hover:text-gray-900 font-medium">
                  Admin
                </a>
              }
              
              <div class="relative" (click)="toggleMenu()">
                <button class="flex items-center gap-2 text-gray-600 hover:text-gray-900">
                  <div class="w-8 h-8 rounded-full bg-primary-100 flex items-center justify-center">
                    <span class="text-primary-700 font-medium text-sm">
                      {{ userInitials }}
                    </span>
                  </div>
                  <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
                  </svg>
                </button>
                
                @if (menuOpen) {
                  <div class="absolute right-0 mt-2 w-48 bg-white rounded-lg shadow-lg border border-gray-200 py-1 z-50">
                    <a routerLink="/account" class="block px-4 py-2 text-gray-700 hover:bg-gray-100">
                      Account Settings
                    </a>
                    <a routerLink="/billing" class="block px-4 py-2 text-gray-700 hover:bg-gray-100">
                      Billing
                    </a>
                    <hr class="my-1">
                    <button (click)="logout()" class="block w-full text-left px-4 py-2 text-red-600 hover:bg-gray-100">
                      Sign Out
                    </button>
                  </div>
                }
              </div>
            } @else {
              <a routerLink="/auth/login" class="text-gray-600 hover:text-gray-900 font-medium">
                Sign In
              </a>
              <a routerLink="/auth/register" class="btn-primary">
                Get Started
              </a>
            }
          </div>
        </div>
      </div>
    </nav>
  `
})
export class NavbarComponent {
  authService = inject(AuthService);
  appName = environment.appName;
  menuOpen = false;

  get userInitials(): string {
    const user = this.authService.currentUser();
    if (user?.firstName && user?.lastName) {
      return `${user.firstName[0]}${user.lastName[0]}`.toUpperCase();
    }
    return user?.email?.[0]?.toUpperCase() ?? 'U';
  }

  toggleMenu(): void {
    this.menuOpen = !this.menuOpen;
  }

  logout(): void {
    this.menuOpen = false;
    this.authService.logout().subscribe();
  }
}
