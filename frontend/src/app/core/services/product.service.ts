import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { 
  Product, 
  ProductPreview, 
  ProductNote, 
  ProductFilterParams, 
  CreateProductRequest 
} from '../models/product.model';
import { PagedResult, PaginationParams } from '../models/common.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly API_URL = `${environment.apiUrl}/products`;

  constructor(private http: HttpClient) {}

  getProducts(
    filters: ProductFilterParams = {}, 
    pagination: PaginationParams = { page: 1, pageSize: 20 }
  ): Observable<PagedResult<Product | ProductPreview>> {
    let params = new HttpParams()
      .set('page', pagination.page.toString())
      .set('pageSize', pagination.pageSize.toString());

    if (filters.search) params = params.set('search', filters.search);
    if (filters.category) params = params.set('category', filters.category);
    if (filters.platform) params = params.set('platform', filters.platform);
    if (filters.market) params = params.set('market', filters.market);
    if (filters.minDemandScore) params = params.set('minDemandScore', filters.minDemandScore.toString());
    if (filters.maxCompetitionScore) params = params.set('maxCompetitionScore', filters.maxCompetitionScore.toString());
    if (filters.minPrice) params = params.set('minPrice', filters.minPrice.toString());
    if (filters.maxPrice) params = params.set('maxPrice', filters.maxPrice.toString());
    if (filters.sortBy) params = params.set('sortBy', filters.sortBy);
    if (filters.sortDescending !== undefined) params = params.set('sortDescending', filters.sortDescending.toString());

    return this.http.get<PagedResult<Product | ProductPreview>>(this.API_URL, { params });
  }

  getProduct(id: string): Observable<Product> {
    return this.http.get<Product>(`${this.API_URL}/${id}`);
  }

  createProduct(request: CreateProductRequest): Observable<Product> {
    return this.http.post<Product>(this.API_URL, request);
  }

  updateProduct(id: string, request: Partial<CreateProductRequest>): Observable<Product> {
    return this.http.put<Product>(`${this.API_URL}/${id}`, request);
  }

  deleteProduct(id: string): Observable<void> {
    return this.http.delete<void>(`${this.API_URL}/${id}`);
  }

  // Favorites
  addFavorite(productId: string): Observable<void> {
    return this.http.post<void>(`${this.API_URL}/${productId}/favorite`, {});
  }

  removeFavorite(productId: string): Observable<void> {
    return this.http.delete<void>(`${this.API_URL}/${productId}/favorite`);
  }

  getFavorites(pagination: PaginationParams = { page: 1, pageSize: 20 }): Observable<PagedResult<Product>> {
    const params = new HttpParams()
      .set('page', pagination.page.toString())
      .set('pageSize', pagination.pageSize.toString());

    return this.http.get<PagedResult<Product>>(`${environment.apiUrl}/me/favorites`, { params });
  }

  // Notes
  getNote(productId: string): Observable<ProductNote> {
    return this.http.get<ProductNote>(`${this.API_URL}/${productId}/note`);
  }

  updateNote(productId: string, note: string): Observable<ProductNote> {
    return this.http.put<ProductNote>(`${this.API_URL}/${productId}/note`, { note });
  }
}
