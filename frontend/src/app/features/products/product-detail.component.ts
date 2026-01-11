import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { BillingService } from '../../core/services/billing.service';
import { AuthService } from '../../core/services/auth.service';
import { Product } from '../../core/models/product.model';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      @if (loading()) {
        <div class="animate-pulse">
          <div class="h-8 bg-gray-200 rounded w-1/2 mb-4"></div>
          <div class="h-96 bg-gray-200 rounded mb-4"></div>
        </div>
      } @else if (product()) {
        <div class="mb-6">
          <a routerLink="/products" class="text-primary-600 hover:underline">← Back to Products</a>
        </div>

        <div class="grid md:grid-cols-2 gap-8">
          <!-- Images -->
          <div>
            <div class="card overflow-hidden mb-4">
              @if (product()!.images?.length) {
                <img 
                  [src]="selectedImage() || product()!.images[0].url" 
                  [alt]="product()!.title"
                  class="w-full h-80 object-cover"
                />
              } @else {
                <div class="w-full h-80 bg-gray-100 flex items-center justify-center text-6xl">📦</div>
              }
            </div>
            
            @if ((product()!.images?.length ?? 0) > 1) {
              <div class="flex gap-2 overflow-x-auto">
                @for (img of product()!.images; track img.id) {
                  <button 
                    (click)="selectedImage.set(img.url)"
                    class="w-20 h-20 flex-shrink-0 rounded-lg overflow-hidden border-2"
                    [class.border-primary-500]="selectedImage() === img.url"
                    [class.border-transparent]="selectedImage() !== img.url"
                  >
                    <img [src]="img.url" [alt]="img.altText" class="w-full h-full object-cover">
                  </button>
                }
              </div>
            }
          </div>

          <!-- Details -->
          <div>
            <div class="flex items-start justify-between mb-4">
              <div>
                <div class="flex items-center gap-2 mb-2">
                  <span class="badge-primary">{{ product()!.category }}</span>
                  @if (product()!.platform) {
                    <span class="badge bg-gray-100 text-gray-700">{{ product()!.platform }}</span>
                  }
                </div>
                <h1 class="text-2xl font-bold text-gray-900">{{ product()!.title }}</h1>
              </div>
              
              @if (authService.isAuthenticated()) {
                <button
                  (click)="toggleFavorite()"
                  class="text-2xl"
                  [title]="product()!.isFavorite ? 'Remove from favorites' : 'Add to favorites'"
                >
                  {{ product()!.isFavorite ? '❤️' : '🤍' }}
                </button>
              }
            </div>

            @if (hasPremiumAccess()) {
              <!-- Premium Content -->
              @if (product()!.description) {
                <p class="text-gray-600 mb-6">{{ product()!.description }}</p>
              }

              <!-- Scores -->
              <div class="card card-body mb-6">
                <h3 class="font-semibold mb-4">Product Scores</h3>
                <div class="space-y-4">
                  <div>
                    <div class="flex justify-between mb-1">
                      <span class="text-gray-600">Demand Score</span>
                      <span class="font-medium">{{ product()!.scoreDemand }}/100</span>
                    </div>
                    <div class="h-3 rounded-full bg-gray-200">
                      <div class="h-full rounded-full bg-green-500" [style.width.%]="product()!.scoreDemand"></div>
                    </div>
                  </div>
                  <div>
                    <div class="flex justify-between mb-1">
                      <span class="text-gray-600">Competition Score</span>
                      <span class="font-medium">{{ product()!.scoreCompetition }}/100</span>
                    </div>
                    <div class="h-3 rounded-full bg-gray-200">
                      <div class="h-full rounded-full bg-yellow-500" [style.width.%]="product()!.scoreCompetition"></div>
                    </div>
                  </div>
                  <div>
                    <div class="flex justify-between mb-1">
                      <span class="text-gray-600">Margin Score</span>
                      <span class="font-medium">{{ product()!.scoreMargin }}/100</span>
                    </div>
                    <div class="h-3 rounded-full bg-gray-200">
                      <div class="h-full rounded-full bg-blue-500" [style.width.%]="product()!.scoreMargin"></div>
                    </div>
                  </div>
                </div>
              </div>

              <!-- Price Range -->
              @if (product()!.priceMin || product()!.priceMax) {
                <div class="card card-body mb-6">
                  <h3 class="font-semibold mb-2">Price Range</h3>
                  <p class="text-2xl font-bold text-gray-900">
                    \${{ product()!.priceMin | number:'1.2-2' }} - \${{ product()!.priceMax | number:'1.2-2' }}
                  </p>
                </div>
              }

              <!-- Markets -->
              @if (product()!.markets?.length) {
                <div class="card card-body mb-6">
                  <h3 class="font-semibold mb-2">Target Markets</h3>
                  <div class="flex flex-wrap gap-2">
                    @for (market of product()!.markets; track market) {
                      <span class="badge bg-gray-100 text-gray-700">{{ market }}</span>
                    }
                  </div>
                </div>
              }

              <!-- Supplier Link -->
              @if (product()!.supplierUrl) {
                <a 
                  [href]="product()!.supplierUrl" 
                  target="_blank"
                  rel="noopener noreferrer"
                  class="btn-primary w-full mb-6"
                >
                  View Supplier 🔗
                </a>
              }

              <!-- Notes -->
              @if (authService.isAuthenticated()) {
                <div class="card card-body">
                  <h3 class="font-semibold mb-2">Your Notes</h3>
                  <textarea
                    [(ngModel)]="noteText"
                    placeholder="Add your notes about this product..."
                    rows="4"
                    class="input"
                  ></textarea>
                  <button 
                    (click)="saveNote()"
                    [disabled]="savingNote()"
                    class="btn-secondary mt-2"
                  >
                    {{ savingNote() ? 'Saving...' : 'Save Note' }}
                  </button>
                </div>
              }
            } @else {
              <!-- Non-premium Content -->
              <div class="card card-body bg-gradient-to-br from-gray-50 to-gray-100">
                <div class="text-center py-8">
                  <span class="text-4xl mb-4 block">🔒</span>
                  <h3 class="text-xl font-bold text-gray-900 mb-2">Premium Content</h3>
                  <p class="text-gray-600 mb-6">
                    Subscribe to see detailed scores, pricing, supplier links, and more.
                  </p>
                  <a routerLink="/pricing" class="btn-primary">
                    View Pricing Plans
                  </a>
                </div>
              </div>
            }

            <!-- Tags -->
            @if (product()!.tags?.length) {
              <div class="mt-6">
                <h3 class="font-semibold mb-2">Tags</h3>
                <div class="flex flex-wrap gap-2">
                  @for (tag of product()!.tags; track tag) {
                    <span class="badge bg-gray-100 text-gray-700">{{ tag }}</span>
                  }
                </div>
              </div>
            }
          </div>
        </div>
      } @else {
        <div class="text-center py-12">
          <p class="text-gray-600">Product not found.</p>
          <a routerLink="/products" class="btn-primary mt-4">Back to Products</a>
        </div>
      }
    </div>
  `
})
export class ProductDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private productService = inject(ProductService);
  private billingService = inject(BillingService);
  authService = inject(AuthService);

  product = signal<Product | null>(null);
  loading = signal(true);
  selectedImage = signal<string | null>(null);
  noteText = '';
  savingNote = signal(false);

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    if (this.authService.isAuthenticated()) {
      this.billingService.checkAccess().subscribe();
    }
    this.loadProduct(id);
  }

  hasPremiumAccess(): boolean {
    return this.billingService.hasPremiumAccess();
  }

  loadProduct(id: string): void {
    this.productService.getProduct(id).subscribe({
      next: (product) => {
        this.product.set(product);
        this.noteText = product.userNote || '';
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  toggleFavorite(): void {
    const p = this.product();
    if (!p) return;

    if (p.isFavorite) {
      this.productService.removeFavorite(p.id).subscribe({
        next: () => this.product.set({ ...p, isFavorite: false })
      });
    } else {
      this.productService.addFavorite(p.id).subscribe({
        next: () => this.product.set({ ...p, isFavorite: true })
      });
    }
  }

  saveNote(): void {
    const p = this.product();
    if (!p) return;

    this.savingNote.set(true);
    this.productService.updateNote(p.id, this.noteText).subscribe({
      next: () => {
        this.savingNote.set(false);
        this.product.set({ ...p, userNote: this.noteText });
      },
      error: () => this.savingNote.set(false)
    });
  }
}
