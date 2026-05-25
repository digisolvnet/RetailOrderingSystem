import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { CartService } from '../../../services/cart.service';
import { OrderService } from '../../../services/order.service';
import { AuthService } from '../../../services/auth.service';
import { CreateOrder, CreateOrderItem } from '../../../models/order.model';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, RouterModule, MatCardModule, MatButtonModule, MatListModule, MatProgressSpinnerModule, MatSnackBarModule],
  templateUrl: './checkout.component.html',
  styleUrls: ['./checkout.component.css']
})
export class CheckoutComponent implements OnInit {
  items: any[] = [];
  total: number = 0;
  loading = false;
  
  constructor(
    private cartService: CartService,
    private orderService: OrderService,
    private authService: AuthService,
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

  placeOrder() {
    this.loading = true;
    const user = this.authService.currentUserValue;
    
    if (!user) {
      this.router.navigate(['/login']);
      return;
    }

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
        this.snackBar.open('Order placed successfully!', 'Close', { duration: 3000 });
        this.router.navigate(['/order-history']);
      },
      error: (err) => {
        this.snackBar.open('Failed to place order: ' + (err.error?.message || 'Unknown error'), 'Close', { duration: 5000 });
        this.loading = false;
      }
    });
  }
}
