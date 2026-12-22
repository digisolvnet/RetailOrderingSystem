import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { ProductService } from '../../../services/product.service';
import { CartService } from '../../../services/cart.service';
import { Product } from '../../../models/product.model';
import { StoreCurrencyPipe } from '../../../pipes/store-currency.pipe';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule, MatGridListModule, MatSnackBarModule,
    FormsModule, MatFormFieldModule, MatInputModule, MatSelectModule, StoreCurrencyPipe
  ],
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.css']
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];

  searchQuery = '';
  selectedCategory = '';
  sortOrder = '';
  categories: string[] = [];

  constructor(
    private productService: ProductService,
    private cartService: CartService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    this.productService.getAllProducts().subscribe(data => {
      this.products = data;
      this.categories = [...new Set(data.map(p => p.categoryName))];
    });
  }

  get filteredProducts(): Product[] {
    let result = this.products;

    if (this.searchQuery) {
      const lowerQuery = this.searchQuery.toLowerCase();
      result = result.filter(p => 
        p.name.toLowerCase().includes(lowerQuery) || 
        p.categoryName.toLowerCase().includes(lowerQuery)
      );
    }

    if (this.selectedCategory) {
      result = result.filter(p => p.categoryName === this.selectedCategory);
    }

    if (this.sortOrder === 'asc') {
      result = result.sort((a, b) => a.price - b.price);
    } else if (this.sortOrder === 'desc') {
      result = result.sort((a, b) => b.price - a.price);
    }

    return result;
  }

  addToCart(product: Product) {
    this.cartService.addToCart(product, 1);
    this.snackBar.open(`${product.name} added to cart!`, 'Close', { duration: 3000 });
  }
}
