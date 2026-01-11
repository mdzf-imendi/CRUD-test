export interface Product {
  id: string;
  title: string;
  description?: string;
  category: string;
  tags: string[];
  markets: string[];
  platform?: string;
  scoreDemand?: number;
  scoreCompetition?: number;
  scoreMargin?: number;
  priceMin?: number;
  priceMax?: number;
  supplierUrl?: string;
  sourceUrl?: string;
  isPublished: boolean;
  createdAt: Date;
  updatedAt: Date;
  images: ProductImage[];
  isFavorite: boolean;
  userNote?: string;
}

export interface ProductPreview {
  id: string;
  title: string;
  category: string;
  tags: string[];
  platform?: string;
  thumbnailUrl?: string;
  createdAt: Date;
}

export interface ProductImage {
  id: string;
  url: string;
  altText?: string;
  sortOrder: number;
}

export interface ProductNote {
  id: string;
  productId: string;
  note: string;
  createdAt: Date;
  updatedAt: Date;
}

export interface ProductFilterParams {
  search?: string;
  category?: string;
  platform?: string;
  market?: string;
  minDemandScore?: number;
  maxCompetitionScore?: number;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: string;
  sortDescending?: boolean;
}

export interface CreateProductRequest {
  title: string;
  description?: string;
  category: string;
  tags?: string[];
  markets?: string[];
  platform?: string;
  scoreDemand: number;
  scoreCompetition: number;
  scoreMargin: number;
  priceMin?: number;
  priceMax?: number;
  supplierUrl?: string;
  sourceUrl?: string;
  isPublished: boolean;
  images?: CreateProductImageRequest[];
}

export interface CreateProductImageRequest {
  url: string;
  altText?: string;
  sortOrder: number;
}
