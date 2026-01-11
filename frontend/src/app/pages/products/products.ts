import { Component, inject, signal } from '@angular/core';
import { ProductService } from '../../services/product';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class ProductsComponent {
  productService = inject(ProductService);
  products = signal<any[]>([]);

  constructor() {
    this.loadProducts();
  }

  loadProducts() {
    this.productService.getProducts().subscribe(res => {
      this.products.set(res.items);
    });
  }
}
