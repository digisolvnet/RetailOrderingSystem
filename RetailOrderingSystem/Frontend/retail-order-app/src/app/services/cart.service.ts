import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { Product } from '../models/product.model';

export interface CartItem {
  product: Product;
  quantity: number;
}

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private itemsSubject = new BehaviorSubject<CartItem[]>([]);
  public items$ = this.itemsSubject.asObservable();

  constructor() {
    const storedCart = localStorage.getItem('cart');
    if (storedCart) {
      this.itemsSubject.next(JSON.parse(storedCart));
    }
  }

  get items(): CartItem[] {
    return this.itemsSubject.value;
  }

  addToCart(product: Product, quantity: number = 1) {
    const currentItems = [...this.items];
    const existing = currentItems.find(i => i.product.id === product.id);

    if (existing) {
      existing.quantity += quantity;
    } else {
      currentItems.push({ product, quantity });
    }

    this.saveCart(currentItems);
  }

  removeFromCart(productId: number) {
    const currentItems = this.items.filter(i => i.product.id !== productId);
    this.saveCart(currentItems);
  }

  updateQuantity(productId: number, quantity: number) {
    const currentItems = [...this.items];
    const existing = currentItems.find(i => i.product.id === productId);
    
    if (existing) {
      existing.quantity = quantity;
      if (existing.quantity <= 0) {
        this.removeFromCart(productId);
        return;
      }
      this.saveCart(currentItems);
    }
  }

  clearCart() {
    this.saveCart([]);
  }

  getTotal(): number {
    return this.items.reduce((total, item) => total + (item.product.price * item.quantity), 0);
  }

  private saveCart(items: CartItem[]) {
    localStorage.setItem('cart', JSON.stringify(items));
    this.itemsSubject.next(items);
  }
}
