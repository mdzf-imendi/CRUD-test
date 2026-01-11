import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { CreateProductRequest } from '../../core/models/product.model';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <div class="mb-6">
        <a routerLink="/admin/products" class="text-primary-600 hover:underline">← Back to Products</a>
      </div>

      <h1 class="text-3xl font-bold text-gray-900 mb-8">
        {{ isEditing ? 'Edit Product' : 'Create Product' }}
      </h1>

      @if (error()) {
        <div class="bg-red-50 text-red-700 p-4 rounded-lg mb-6">
          {{ error() }}
        </div>
      }

      <form (ngSubmit)="onSubmit()" class="space-y-6">
        <div class="card card-body space-y-6">
          <div>
            <label for="title" class="label">Title *</label>
            <input
              type="text"
              id="title"
              [(ngModel)]="product.title"
              name="title"
              class="input"
              required
            />
          </div>

          <div>
            <label for="description" class="label">Description</label>
            <textarea
              id="description"
              [(ngModel)]="product.description"
              name="description"
              rows="4"
              class="input"
            ></textarea>
          </div>

          <div class="grid grid-cols-2 gap-4">
            <div>
              <label for="category" class="label">Category *</label>
              <select [(ngModel)]="product.category" name="category" class="input" required>
                <option value="">Select category</option>
                <option value="Electronics">Electronics</option>
                <option value="Home & Garden">Home & Garden</option>
                <option value="Kitchen">Kitchen</option>
                <option value="Pet Supplies">Pet Supplies</option>
                <option value="Health & Wellness">Health & Wellness</option>
                <option value="Sports & Outdoors">Sports & Outdoors</option>
                <option value="Beauty">Beauty</option>
                <option value="Automotive">Automotive</option>
              </select>
            </div>
            <div>
              <label for="platform" class="label">Platform</label>
              <select [(ngModel)]="product.platform" name="platform" class="input">
                <option value="">Select platform</option>
                <option value="Shopify">Shopify</option>
                <option value="Amazon">Amazon</option>
                <option value="Etsy">Etsy</option>
                <option value="eBay">eBay</option>
              </select>
            </div>
          </div>

          <div>
            <label for="tags" class="label">Tags (comma-separated)</label>
            <input
              type="text"
              id="tags"
              [(ngModel)]="tagsString"
              name="tags"
              class="input"
              placeholder="e.g., LED, Lights, Home Decor"
            />
          </div>

          <div>
            <label for="markets" class="label">Markets (comma-separated)</label>
            <input
              type="text"
              id="markets"
              [(ngModel)]="marketsString"
              name="markets"
              class="input"
              placeholder="e.g., US, UK, DE"
            />
          </div>
        </div>

        <div class="card card-body space-y-6">
          <h3 class="font-semibold">Scores (1-100)</h3>
          <div class="grid grid-cols-3 gap-4">
            <div>
              <label for="scoreDemand" class="label">Demand Score *</label>
              <input
                type="number"
                id="scoreDemand"
                [(ngModel)]="product.scoreDemand"
                name="scoreDemand"
                min="1"
                max="100"
                class="input"
                required
              />
            </div>
            <div>
              <label for="scoreCompetition" class="label">Competition Score *</label>
              <input
                type="number"
                id="scoreCompetition"
                [(ngModel)]="product.scoreCompetition"
                name="scoreCompetition"
                min="1"
                max="100"
                class="input"
                required
              />
            </div>
            <div>
              <label for="scoreMargin" class="label">Margin Score *</label>
              <input
                type="number"
                id="scoreMargin"
                [(ngModel)]="product.scoreMargin"
                name="scoreMargin"
                min="1"
                max="100"
                class="input"
                required
              />
            </div>
          </div>
        </div>

        <div class="card card-body space-y-6">
          <h3 class="font-semibold">Pricing & Links</h3>
          <div class="grid grid-cols-2 gap-4">
            <div>
              <label for="priceMin" class="label">Min Price ($)</label>
              <input
                type="number"
                id="priceMin"
                [(ngModel)]="product.priceMin"
                name="priceMin"
                step="0.01"
                min="0"
                class="input"
              />
            </div>
            <div>
              <label for="priceMax" class="label">Max Price ($)</label>
              <input
                type="number"
                id="priceMax"
                [(ngModel)]="product.priceMax"
                name="priceMax"
                step="0.01"
                min="0"
                class="input"
              />
            </div>
          </div>
          <div>
            <label for="supplierUrl" class="label">Supplier URL</label>
            <input
              type="url"
              id="supplierUrl"
              [(ngModel)]="product.supplierUrl"
              name="supplierUrl"
              class="input"
              placeholder="https://..."
            />
          </div>
          <div>
            <label for="imageUrl" class="label">Image URL</label>
            <input
              type="url"
              id="imageUrl"
              [(ngModel)]="imageUrl"
              name="imageUrl"
              class="input"
              placeholder="https://..."
            />
          </div>
        </div>

        <div class="card card-body">
          <label class="flex items-center gap-3">
            <input
              type="checkbox"
              [(ngModel)]="product.isPublished"
              name="isPublished"
              class="rounded border-gray-300 w-5 h-5"
            />
            <span class="font-medium">Publish this product</span>
          </label>
          <p class="text-sm text-gray-600 mt-1">Published products are visible to all users</p>
        </div>

        <div class="flex justify-end gap-4">
          <a routerLink="/admin/products" class="btn-secondary">Cancel</a>
          <button type="submit" [disabled]="loading()" class="btn-primary">
            @if (loading()) {
              <span class="animate-spin mr-2">⏳</span>
            }
            {{ isEditing ? 'Update Product' : 'Create Product' }}
          </button>
        </div>
      </form>
    </div>
  `
})
export class ProductFormComponent implements OnInit {
  private productService = inject(ProductService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  isEditing = false;
  productId: string | null = null;
  loading = signal(false);
  error = signal<string | null>(null);

  product: CreateProductRequest = {
    title: '',
    description: '',
    category: '',
    platform: '',
    tags: [],
    markets: [],
    scoreDemand: 50,
    scoreCompetition: 50,
    scoreMargin: 50,
    priceMin: undefined,
    priceMax: undefined,
    supplierUrl: '',
    sourceUrl: '',
    isPublished: false,
    images: []
  };

  tagsString = '';
  marketsString = '';
  imageUrl = '';

  ngOnInit(): void {
    this.productId = this.route.snapshot.params['id'];
    if (this.productId) {
      this.isEditing = true;
      this.loadProduct();
    }
  }

  loadProduct(): void {
    this.productService.getProduct(this.productId!).subscribe({
      next: (p) => {
        this.product = {
          title: p.title,
          description: p.description ?? '',
          category: p.category,
          platform: p.platform ?? '',
          tags: p.tags,
          markets: p.markets,
          scoreDemand: p.scoreDemand ?? 50,
          scoreCompetition: p.scoreCompetition ?? 50,
          scoreMargin: p.scoreMargin ?? 50,
          priceMin: p.priceMin,
          priceMax: p.priceMax,
          supplierUrl: p.supplierUrl ?? '',
          sourceUrl: p.sourceUrl ?? '',
          isPublished: p.isPublished
        };
        this.tagsString = p.tags?.join(', ') ?? '';
        this.marketsString = p.markets?.join(', ') ?? '';
        this.imageUrl = p.images?.[0]?.url ?? '';
      }
    });
  }

  onSubmit(): void {
    this.product.tags = this.tagsString.split(',').map(t => t.trim()).filter(t => t);
    this.product.markets = this.marketsString.split(',').map(m => m.trim()).filter(m => m);
    
    if (this.imageUrl) {
      this.product.images = [{ url: this.imageUrl, sortOrder: 0 }];
    }

    this.loading.set(true);
    this.error.set(null);

    const request$ = this.isEditing
      ? this.productService.updateProduct(this.productId!, this.product)
      : this.productService.createProduct(this.product);

    request$.subscribe({
      next: () => {
        this.router.navigate(['/admin/products']);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.detail || 'Failed to save product');
      }
    });
  }
}
