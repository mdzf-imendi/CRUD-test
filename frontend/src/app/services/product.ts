import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private apiUrl = 'http://localhost:5000/api/product';

  constructor(private http: HttpClient) {}

  getProducts(page: number = 1, pageSize: number = 10, search?: string, category?: string) {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);
    
    if (search) params = params.set('search', search);
    if (category) params = params.set('category', category);

    return this.http.get<any>(this.apiUrl, { params });
  }

  getProduct(id: string) {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  createProduct(product: any) {
    return this.http.post(this.apiUrl, product);
  }
}
