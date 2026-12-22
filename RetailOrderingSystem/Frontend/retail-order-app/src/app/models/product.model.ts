export interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
  imageUrl: string;
  categoryId: number;
  categoryName: string;
  brandId: number;
  brandName: string;
  packagingId: number;
  packagingName: string;
}

export interface SaveProduct {
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
  imageUrl: string;
  categoryId: number;
  brandId: number;
  packagingId: number;
}

export interface LookupItem {
  id: number;
  name: string;
}

export interface ProductLookups {
  categories: LookupItem[];
  brands: LookupItem[];
  packagings: LookupItem[];
}
