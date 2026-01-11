import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/product.model';
import { PagedResult } from '../../core/models/common.model';

@Component({
  selector: 'app-products-manager',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <div class="flex justify-between items-center mb-8">
        <h1 class="text-3xl font-bold text-gray-900">Manage Products</h1>
        <a routerLink="/admin/products/new" class="btn-primary">
          + Add Product
        </a>
      </div>

      <div class="card mb-6">
        <div class="card-body">
          <input
            type="text"
            [(ngModel)]="searchQuery"
            (input)="onSearch()"
            placeholder="Search products..."
            class="input max-w-md"
          />
        </div>
      </div>

      @if (loading()) {
        <div class="card">
          <div class="p-4 space-y-4">
            @for (i of [1,2,3,4,5]; track i) {
              <div class="animate-pulse flex items-center gap-4">
                <div class="w-16 h-16 bg-gray-200 rounded"></div>
                <div class="flex-1">
                  <div class="h-4 bg-gray-200 rounded w-1/4 mb-2"></div>
                  <div class="h-3 bg-gray-200 rounded w-1/6"></div>
                </div>
              </div>
            }
          </div>
        </div>
      } @else {
        <div class="card overflow-hidden">
          <table class="w-full">
            <thead class="bg-gray-50">
              <tr>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Product</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Category</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Created</th>
                <th class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase">Actions</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-gray-200">
              @for (product of products().items; track product.id) {
                <tr class="hover:bg-gray-50">
                  <td class="px-6 py-4">
                    <div class="flex items-center gap-3">
                      @if (getProductImage(product)) {
                        <img [src]="getProductImage(product)" class="w-12 h-12 rounded object-cover">
                      } @else {
                        <div class="w-12 h-12 bg-gray-100 rounded flex items-center justify-center">📦</div>
                      }
                      <span class="font-medium text-gray-900">{{ product.title }}</span>
                    </div>
                  </td>
                  <td class="px-6 py-4 text-gray-600">{{ product.category }}</td>
                  <td class="px-6 py-4">
                    <span 
                      class="badge"
                      [class.badge-success]="product.isPublished"
                      [class.badge-warning]="!product.isPublished"
                    >
                      {{ product.isPublished ? 'Published' : 'Draft' }}
                    </span>
                  </td>
                  <td class="px-6 py-4 text-gray-600">{{ product.createdAt | date:'mediumDate' }}</td>
                  <td class="px-6 py-4 text-right">
                    <a [routerLink]="['/admin/products', product.id, 'edit']" class="text-primary-600 hover:underline mr-4">
                      Edit
                    </a>
                    <button (click)="deleteProduct(product.id)" class="text-red-600 hover:underline">
                      Delete
                    </button>
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>

        @if (products().totalPages > 1) {
          <div class="flex justify-center gap-2 mt-6">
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
export class ProductsManagerComponent implements OnInit {
  private productService = inject(ProductService);

  products = signal<PagedResult<Product>>({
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

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading.set(true);
    this.productService.getProducts(
      { search: this.searchQuery },
      { page: this.currentPage, pageSize: 20 }
    ).subscribe({
      next: (result) => {
        this.products.set(result as PagedResult<Product>);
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
  }

  deleteProduct(id: string): void {
    if (confirm('Are you sure you want to delete this product?')) {
      this.productService.deleteProduct(id).subscribe({
        next: () => this.loadProducts()
      });
    }
  }

  getProductImage(product: Product): string | null {
    return product.images?.[0]?.url ?? null;
  }
}
