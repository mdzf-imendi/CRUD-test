import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { BillingService } from '../../core/services/billing.service';
import { AuthService } from '../../core/services/auth.service';
import { Product, ProductPreview, ProductFilterParams } from '../../core/models/product.model';
import { PagedResult } from '../../core/models/common.model';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <div class="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 mb-8">
        <h1 class="text-3xl font-bold text-gray-900">Winning Products</h1>
        
        <div class="flex items-center gap-4">
          <input
            type="text"
            [(ngModel)]="searchQuery"
            (input)="onSearch()"
            placeholder="Search products..."
            class="input w-64"
          />
        </div>
      </div>

      <!-- Filters -->
      <div class="card card-body mb-8">
        <div class="grid grid-cols-2 md:grid-cols-4 gap-4">
          <div>
            <label class="label">Category</label>
            <select [(ngModel)]="filters.category" (change)="loadProducts()" class="input">
              <option value="">All Categories</option>
              @for (cat of categories; track cat) {
                <option [value]="cat">{{ cat }}</option>
              }
            </select>
          </div>
          <div>
            <label class="label">Platform</label>
            <select [(ngModel)]="filters.platform" (change)="loadProducts()" class="input">
              <option value="">All Platforms</option>
              <option value="Shopify">Shopify</option>
              <option value="Amazon">Amazon</option>
              <option value="Etsy">Etsy</option>
              <option value="eBay">eBay</option>
            </select>
          </div>
          <div>
            <label class="label">Sort By</label>
            <select [(ngModel)]="filters.sortBy" (change)="loadProducts()" class="input">
              <option value="">Newest</option>
              <option value="demand">Demand Score</option>
              <option value="competition">Competition</option>
              <option value="margin">Margin</option>
            </select>
          </div>
          <div>
            <label class="label">Min Demand Score</label>
            <input
              type="number"
              [(ngModel)]="filters.minDemandScore"
              (change)="loadProducts()"
              placeholder="0-100"
              min="0"
              max="100"
              class="input"
            />
          </div>
        </div>
      </div>

      @if (!hasPremiumAccess()) {
        <div class="bg-gradient-to-r from-primary-500 to-primary-600 text-white rounded-xl p-6 mb-8">
          <div class="flex items-center justify-between">
            <div>
              <h2 class="text-xl font-bold mb-2">Unlock Full Access</h2>
              <p class="text-primary-100">Subscribe to see all product details, scores, and supplier links.</p>
            </div>
            <a routerLink="/pricing" class="btn bg-white text-primary-600 hover:bg-primary-50">
              View Plans
            </a>
          </div>
        </div>
      }

      @if (loading()) {
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          @for (i of [1,2,3,4,5,6]; track i) {
            <div class="card animate-pulse">
              <div class="h-48 bg-gray-200"></div>
              <div class="p-4 space-y-3">
                <div class="h-4 bg-gray-200 rounded w-3/4"></div>
                <div class="h-3 bg-gray-200 rounded w-1/2"></div>
              </div>
            </div>
          }
        </div>
      } @else if (products().items.length === 0) {
        <div class="text-center py-12">
          <p class="text-gray-600">No products found matching your criteria.</p>
        </div>
      } @else {
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          @for (product of products().items; track product.id) {
            <a [routerLink]="['/products', product.id]" class="card hover:shadow-lg transition-shadow">
              <div class="h-48 bg-gray-100 relative overflow-hidden">
                @if (getProductImage(product)) {
                  <img [src]="getProductImage(product)" [alt]="product.title" class="w-full h-full object-cover">
                } @else {
                  <div class="w-full h-full flex items-center justify-center text-4xl">📦</div>
                }
                @if (isFullProduct(product) && product.isFavorite) {
                  <span class="absolute top-2 right-2 text-red-500">❤️</span>
                }
              </div>
              <div class="p-4">
                <div class="flex items-center gap-2 mb-2">
                  <span class="badge-primary">{{ product.category }}</span>
                  @if (product.platform) {
                    <span class="badge bg-gray-100 text-gray-700">{{ product.platform }}</span>
                  }
                </div>
                <h3 class="font-semibold text-gray-900 mb-2">{{ product.title }}</h3>
                
                @if (hasPremiumAccess() && isFullProduct(product)) {
                  <div class="space-y-2">
                    <div class="flex items-center justify-between text-sm">
                      <span class="text-gray-600">Demand</span>
                      <div class="flex items-center gap-2">
                        <div class="w-20 h-2 rounded-full bg-gray-200">
                          <div class="h-full rounded-full bg-green-500" [style.width.%]="product.scoreDemand"></div>
                        </div>
                        <span class="font-medium">{{ product.scoreDemand }}</span>
                      </div>
                    </div>
                    <div class="flex items-center justify-between text-sm">
                      <span class="text-gray-600">Competition</span>
                      <div class="flex items-center gap-2">
                        <div class="w-20 h-2 rounded-full bg-gray-200">
                          <div class="h-full rounded-full bg-yellow-500" [style.width.%]="product.scoreCompetition"></div>
                        </div>
                        <span class="font-medium">{{ product.scoreCompetition }}</span>
                      </div>
                    </div>
                  </div>
                } @else {
                  <div class="blur-premium">
                    <div class="space-y-2">
                      <div class="flex items-center justify-between text-sm">
                        <span class="text-gray-600">Demand</span>
                        <span class="font-medium">85</span>
                      </div>
                      <div class="flex items-center justify-between text-sm">
                        <span class="text-gray-600">Competition</span>
                        <span class="font-medium">45</span>
                      </div>
                    </div>
                  </div>
                }
              </div>
            </a>
          }
        </div>

        <!-- Pagination -->
        @if (products().totalPages > 1) {
          <div class="flex justify-center gap-2 mt-8">
            <button
              (click)="goToPage(currentPage - 1)"
              [disabled]="!products().hasPreviousPage"
              class="btn-secondary"
            >
              Previous
            </button>
            <span class="flex items-center px-4 text-gray-600">
              Page {{ currentPage }} of {{ products().totalPages }}
            </span>
            <button
              (click)="goToPage(currentPage + 1)"
              [disabled]="!products().hasNextPage"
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
export class ProductListComponent implements OnInit {
  private productService = inject(ProductService);
  private billingService = inject(BillingService);
  private authService = inject(AuthService);

  products = signal<PagedResult<Product | ProductPreview>>({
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
  searchQuery = '';
  filters: ProductFilterParams = {};
  categories = ['Electronics', 'Home & Garden', 'Kitchen', 'Pet Supplies', 'Health & Wellness', 'Sports & Outdoors', 'Beauty', 'Automotive'];

  ngOnInit(): void {
    if (this.authService.isAuthenticated()) {
      this.billingService.checkAccess().subscribe();
    }
    this.loadProducts();
  }

  hasPremiumAccess(): boolean {
    return this.billingService.hasPremiumAccess();
  }

  loadProducts(): void {
    this.loading.set(true);
    this.productService.getProducts(
      { ...this.filters, search: this.searchQuery },
      { page: this.currentPage, pageSize: 20 }
    ).subscribe({
      next: (result) => {
        this.products.set(result);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  onSearch(): void {
    this.currentPage = 1;
    this.loadProducts();
  }

  goToPage(page: number): void {
    this.currentPage = page;
    this.loadProducts();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  getProductImage(product: Product | ProductPreview): string | null {
    if ('images' in product && product.images?.length > 0) {
      return product.images[0].url;
    }
    if ('thumbnailUrl' in product && product.thumbnailUrl) {
      return product.thumbnailUrl;
    }
    return null;
  }

  isFullProduct(product: Product | ProductPreview): product is Product {
    return 'scoreDemand' in product;
  }
}
