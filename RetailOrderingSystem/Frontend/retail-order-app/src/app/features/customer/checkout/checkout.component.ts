import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatRadioModule } from '@angular/material/radio';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { CartService } from '../../../services/cart.service';
import { OrderService } from '../../../services/order.service';
import { AuthService } from '../../../services/auth.service';
import { CurrencyService } from '../../../services/currency.service';
import { CreateOrder, CreateOrderItem, Order } from '../../../models/order.model';
import { StoreCurrencyPipe } from '../../../pipes/store-currency.pipe';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    MatCardModule,
    MatButtonModule,
    MatListModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatRadioModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    StoreCurrencyPipe
  ],
  templateUrl: './checkout.component.html',
  styleUrls: ['./checkout.component.css']
})
export class CheckoutComponent implements OnInit {
  items: any[] = [];
  total: number = 0;
  loading = false;
  paymentStatusText = '';
  placedOrder: Order | null = null;
  placedPaymentLabel = '';

  paymentMethod: 'upi' | 'card' | 'cod' = 'upi';
  upiId = '';
  cardNumber = '';
  cardExpiry = '';
  cardCvv = '';
  
  constructor(
    private cartService: CartService,
    private orderService: OrderService,
    private authService: AuthService,
    public currencyService: CurrencyService,
    private router: Router,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    this.items = this.cartService.items;
    this.total = this.cartService.getTotal();
    if (this.items.length === 0) {
      this.router.navigate(['/cart']);
    }
  }

  isPaymentValid(): boolean {
    if (this.paymentMethod === 'cod') {
      return true;
    }
    if (this.paymentMethod === 'upi') {
      return this.upiId.trim().includes('@') && this.upiId.trim().length >= 5;
    }
    if (this.paymentMethod === 'card') {
      const digits = this.cardNumber.replace(/\s+/g, '');
      return digits.length >= 12 && this.cardExpiry.trim().length >= 4 && this.cardCvv.trim().length >= 3;
    }
    return false;
  }

  placeOrder() {
    if (!this.isPaymentValid()) {
      this.snackBar.open('Please enter valid payment details.', 'Close', { duration: 3000 });
      return;
    }

    const user = this.authService.currentUserValue;
    if (!user) {
      this.router.navigate(['/login']);
      return;
    }

    this.loading = true;
    this.paymentStatusText = this.paymentMethod === 'cod' ? 'Placing order...' : 'Processing payment...';

    const delayMs = this.paymentMethod === 'cod' ? 300 : 1200;
    setTimeout(() => {
      const orderItems: CreateOrderItem[] = this.items.map(i => ({
        productId: i.product.id,
        quantity: i.quantity
      }));

      const createOrder: CreateOrder = {
        userId: user.id,
        items: orderItems
      };

      this.orderService.createOrder(createOrder).subscribe({
        next: (order) => {
          this.cartService.clearCart();
          this.loading = false;
          this.paymentStatusText = '';
          this.placedOrder = order;
          this.placedPaymentLabel =
            this.paymentMethod === 'cod'
              ? 'Cash on Delivery (COD)'
              : this.paymentMethod === 'upi'
                ? `UPI (${this.upiId})`
                : 'Credit / Debit Card';
          const msg =
            this.paymentMethod === 'cod'
              ? `Order placed (COD)! Your Token #${order.tokenNumber}`
              : `Payment successful via ${this.paymentMethod.toUpperCase()}! Token #${order.tokenNumber}`;
          this.snackBar.open(msg, 'Close', { duration: 4000 });
        },
        error: (err) => {
          this.snackBar.open('Failed to place order: ' + (err.error?.message || 'Unknown error'), 'Close', { duration: 5000 });
          this.loading = false;
          this.paymentStatusText = '';
        }
      });
    }, delayMs);
  }

  printBill() {
    window.print();
  }
}
