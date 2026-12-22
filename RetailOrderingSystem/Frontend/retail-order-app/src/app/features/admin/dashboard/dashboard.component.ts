import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { OrderService } from '../../../services/order.service';
import { ProductService } from '../../../services/product.service';
import { CurrencyService, StoreInstance } from '../../../services/currency.service';
import { RealtimeService } from '../../../services/realtime.service';
import { Order } from '../../../models/order.model';
import { LookupItem, Product, SaveProduct } from '../../../models/product.model';
import { StoreCurrencyPipe } from '../../../pipes/store-currency.pipe';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatTableModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatSnackBarModule,
    StoreCurrencyPipe
  ],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit, OnDestroy {
  orders: Order[] = [];
  filteredOrders: Order[] = [];
  totalRevenue: number = 0;
  totalOrders: number = 0;
  displayedColumns: string[] = ['tokenNumber', 'date', 'amount', 'status'];
  orderSearchDate = '';
  orderSearchToken = '';
  private sub = new Subscription();

  products: Product[] = [];
  menuColumns: string[] = ['name', 'category', 'brand', 'price', 'stock', 'actions'];
  instances: StoreInstance[] = [];
  instanceColumns: string[] = ['shopName', 'currencyCode', 'database', 'webUrl', 'apiUrl', 'actions'];
  newInstance = {
    shopName: '',
    storeKey: '',
    currencyCode: 'INR',
    apiPort: 5283,
    webPort: 4203,
    domain: '',
    autoStart: true
  };
  categories: LookupItem[] = [];
  brands: LookupItem[] = [];
  packagings: LookupItem[] = [];

  editingProductId: number | null = null;
  productForm: SaveProduct = this.createEmptyForm();
  uploadingImage = false;

  selectedCurrency = 'USD';
  currencies = [
    { code: 'INR', label: 'INR (₹) — Indian Rupee' },
    { code: 'USD', label: 'USD ($) — US Dollar' },
    { code: 'EUR', label: 'EUR (€) — Euro' },
    { code: 'GBP', label: 'GBP (£) — British Pound' },
    { code: 'AED', label: 'AED — UAE Dirham' }
  ];

  constructor(
    private orderService: OrderService,
    private productService: ProductService,
    private currencyService: CurrencyService,
    private realtimeService: RealtimeService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    this.sub.add(
      this.currencyService.currencyCode$.subscribe(code => {
        this.selectedCurrency = code;
      })
    );

    this.loadOrders();
    this.loadProducts();

    this.sub.add(
      this.realtimeService.ordersUpdated$.subscribe(() => {
        this.loadOrders();
      })
    );
    this.sub.add(
      this.realtimeService.menuUpdated$.subscribe(() => {
        this.loadProducts();
      })
    );

    this.productService.getLookups().subscribe(lookups => {
      this.categories = lookups.categories;
      this.brands = lookups.brands;
      this.packagings = lookups.packagings;
    });

    this.currencyService.getStoreInstances().subscribe(data => {
      this.instances = data;
    });
  }

  createInstance() {
    if (!this.newInstance.shopName.trim()) {
      this.snackBar.open('Please enter a Shop Name.', 'Close', { duration: 3000 });
      return;
    }
    if (!this.newInstance.storeKey.trim()) {
      this.newInstance.storeKey = this.newInstance.shopName.toLowerCase().replace(/[^a-z0-9]/g, '');
    }
    this.currencyService.createStoreInstance(this.newInstance).subscribe({
      next: (created) => {
        this.instances = [...this.instances, created];
        this.snackBar.open(`Instance & Docker config created for ${created.shopName}!`, 'Close', { duration: 4000 });
        this.newInstance = {
          shopName: '',
          storeKey: '',
          currencyCode: 'INR',
          apiPort: this.newInstance.apiPort + 1,
          webPort: this.newInstance.webPort + 1,
          domain: '',
          autoStart: true
        };
      },
      error: () => this.snackBar.open('Failed to create store instance.', 'Close', { duration: 3000 })
    });
  }

  deployInstance(storeKey: string) {
    this.currencyService.deployStoreInstance(storeKey).subscribe({
      next: (res) => this.snackBar.open(res.message, 'Close', { duration: 3500 }),
      error: (err) => this.snackBar.open(err.error?.message || 'Deploy failed.', 'Close', { duration: 3500 })
    });
  }

  loadOrders() {
    this.orderService.getAllOrders().subscribe(data => {
      this.orders = data;
      this.totalOrders = data.length;
      this.totalRevenue = data.reduce((acc, order) => acc + order.totalAmount, 0);
      this.applyOrderFilter();
    });
  }

  ngOnDestroy() {
    this.sub.unsubscribe();
  }

  applyOrderFilter() {
    const tokenTerm = this.orderSearchToken.trim().replace('#', '');
    this.filteredOrders = this.orders.filter(o => {
      const d = new Date(o.orderDate);
      const yyyy = d.getFullYear();
      const mm = String(d.getMonth() + 1).padStart(2, '0');
      const dd = String(d.getDate()).padStart(2, '0');
      const orderDateStr = `${yyyy}-${mm}-${dd}`;

      const matchesDate = !this.orderSearchDate || orderDateStr === this.orderSearchDate;
      const matchesToken = !tokenTerm || String(o.tokenNumber) === tokenTerm;
      return matchesDate && matchesToken;
    });
  }

  clearOrderFilter() {
    this.orderSearchDate = '';
    this.orderSearchToken = '';
    this.applyOrderFilter();
  }

  saveCurrency() {
    this.currencyService.updateCurrency(this.selectedCurrency).subscribe({
      next: (res) => {
        this.snackBar.open(`Store currency updated to ${res.currencyCode}!`, 'Close', { duration: 3000 });
      },
      error: () => {
        this.snackBar.open('Failed to update currency.', 'Close', { duration: 3000 });
      }
    });
  }

  createEmptyForm(): SaveProduct {
    return {
      name: '',
      description: '',
      price: 0,
      stockQuantity: 50,
      imageUrl: 'https://images.unsplash.com/photo-1513104890138-7c749659a591?w=500',
      categoryId: 1,
      brandId: 1,
      packagingId: 1
    };
  }

  loadProducts() {
    this.productService.getAllProducts().subscribe(data => {
      this.products = data;
    });
  }

  editProduct(product: Product) {
    this.editingProductId = product.id;
    this.productForm = {
      name: product.name,
      description: product.description,
      price: product.price,
      stockQuantity: product.stockQuantity,
      imageUrl: product.imageUrl,
      categoryId: product.categoryId,
      brandId: product.brandId,
      packagingId: product.packagingId
    };
  }

  cancelEdit() {
    this.editingProductId = null;
    this.productForm = this.createEmptyForm();
  }

  saveProduct() {
    if (!this.productForm.name.trim() || this.productForm.price <= 0) {
      this.snackBar.open('Please enter a valid item name and price.', 'Close', { duration: 3000 });
      return;
    }

    if (this.editingProductId !== null) {
      this.productService.updateProduct(this.editingProductId, this.productForm).subscribe({
        next: () => {
          this.snackBar.open('Menu item updated!', 'Close', { duration: 3000 });
          this.cancelEdit();
          this.loadProducts();
        },
        error: () => this.snackBar.open('Failed to update menu item.', 'Close', { duration: 3000 })
      });
    } else {
      this.productService.createProduct(this.productForm).subscribe({
        next: () => {
          this.snackBar.open('Menu item added!', 'Close', { duration: 3000 });
          this.cancelEdit();
          this.loadProducts();
        },
        error: () => this.snackBar.open('Failed to add menu item.', 'Close', { duration: 3000 })
      });
    }
  }

  onImageSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    this.uploadingImage = true;
    this.productService.uploadImage(file).subscribe({
      next: (res) => {
        this.productForm.imageUrl = res.imageUrl;
        this.uploadingImage = false;
        this.snackBar.open('Image uploaded!', 'Close', { duration: 2500 });
      },
      error: () => {
        this.uploadingImage = false;
        this.snackBar.open('Image upload failed.', 'Close', { duration: 3000 });
      }
    });
  }

  deleteProduct(id: number) {
    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.snackBar.open('Menu item deleted!', 'Close', { duration: 3000 });
        if (this.editingProductId === id) {
          this.cancelEdit();
        }
        this.loadProducts();
      },
      error: () => this.snackBar.open('Cannot delete item (may be in existing orders).', 'Close', { duration: 4000 })
    });
  }
}
