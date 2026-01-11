import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/product.model';
import { PagedResult } from '../../core/models/common.model';

@Component({
  selector: 'app-favorites',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">My Favorites</h1>

      @if (loading()) {
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          @for (i of [1,2,3]; track i) {
            <div class="card animate-pulse">
              <div class="h-48 bg-gray-200"></div>
              <div class="p-4 space-y-3">
                <div class="h-4 bg-gray-200 rounded w-3/4"></div>
              </div>
            </div>
          }
        </div>
      } @else if (favorites().items.length === 0) {
        <div class="text-center py-12 card card-body">
          <span class="text-4xl mb-4 block">💔</span>
          <h2 class="text-xl font-semibold text-gray-900 mb-2">No favorites yet</h2>
          <p class="text-gray-600 mb-6">Start browsing products and save your favorites!</p>
          <a routerLink="/products" class="btn-primary">Browse Products</a>
        </div>
      } @else {
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          @for (product of favorites().items; track product.id) {
            <div class="card hover:shadow-lg transition-shadow">
              <a [routerLink]="['/products', product.id]" class="block">
                <div class="h-48 bg-gray-100 relative overflow-hidden">
                  @if (product.images?.length) {
                    <img [src]="product.images[0].url" [alt]="product.title" class="w-full h-full object-cover">
                  } @else {
                    <div class="w-full h-full flex items-center justify-center text-4xl">📦</div>
                  }
                </div>
                <div class="p-4">
                  <div class="flex items-center gap-2 mb-2">
                    <span class="badge-primary">{{ product.category }}</span>
                  </div>
                  <h3 class="font-semibold text-gray-900">{{ product.title }}</h3>
                </div>
              </a>
              <div class="px-4 pb-4">
                <button
                  (click)="removeFavorite(product.id)"
                  class="text-sm text-red-600 hover:text-red-700"
                >
                  Remove from favorites
                </button>
              </div>
            </div>
          }
        </div>

        @if (favorites().totalPages > 1) {
          <div class="flex justify-center gap-2 mt-8">
            <button
              (click)="goToPage(currentPage - 1)"
              [disabled]="!favorites().hasPreviousPage"
              class="btn-secondary"
            >
              Previous
            </button>
            <span class="flex items-center px-4 text-gray-600">
              Page {{ currentPage }} of {{ favorites().totalPages }}
            </span>
            <button
              (click)="goToPage(currentPage + 1)"
              [disabled]="!favorites().hasNextPage"
              class="btn-secondary"
            >
              Next
            </button>
          </div>
        }
      }
    </div>
  `
})
export class FavoritesComponent implements OnInit {
  private productService = inject(ProductService);

  favorites = signal<PagedResult<Product>>({
    items: [],
    page: 1,
    pageSize: 20,
    totalCount: 0,
    totalPages: 0,
    hasPreviousPage: false,
    hasNextPage: false
  });
  loading = signal(true);
  currentPage = 1;

  ngOnInit(): void {
    this.loadFavorites();
  }

  loadFavorites(): void {
    this.loading.set(true);
    this.productService.getFavorites({ page: this.currentPage, pageSize: 20 }).subscribe({
      next: (result) => {
        this.favorites.set(result);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  removeFavorite(productId: string): void {
    this.productService.removeFavorite(productId).subscribe({
      next: () => {
        const current = this.favorites();
        this.favorites.set({
          ...current,
          items: current.items.filter(p => p.id !== productId),
          totalCount: current.totalCount - 1
        });
      }
    });
  }

  goToPage(page: number): void {
    this.currentPage = page;
    this.loadFavorites();
  }
}
