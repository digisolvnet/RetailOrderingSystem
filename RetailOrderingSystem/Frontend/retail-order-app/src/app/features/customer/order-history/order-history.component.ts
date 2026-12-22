import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { OrderService } from '../../../services/order.service';
import { AuthService } from '../../../services/auth.service';
import { RealtimeService } from '../../../services/realtime.service';
import { Order, OrderStatus } from '../../../models/order.model';
import { StoreCurrencyPipe } from '../../../pipes/store-currency.pipe';

@Component({
  selector: 'app-order-history',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatTableModule,
    MatChipsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    StoreCurrencyPipe
  ],
  templateUrl: './order-history.component.html',
  styleUrls: ['./order-history.component.css']
})
export class OrderHistoryComponent implements OnInit, OnDestroy {
  orders: Order[] = [];
  filteredOrders: Order[] = [];
  displayedColumns: string[] = ['tokenNumber', 'date', 'amount', 'status', 'items'];
  OrderStatus = OrderStatus;
  selectedDate = '';
  searchToken = '';
  private sub = new Subscription();

  constructor(
    private orderService: OrderService,
    private authService: AuthService,
    private realtimeService: RealtimeService
  ) {}

  ngOnInit() {
    this.loadOrders();
    this.sub.add(
      this.realtimeService.ordersUpdated$.subscribe(() => {
        this.loadOrders();
      })
    );
  }

  loadOrders() {
    const user = this.authService.currentUserValue;
    if (user) {
      this.orderService.getOrdersForUser(user.id).subscribe(data => {
        this.orders = data;
        this.applyFilter();
      });
    }
  }

  ngOnDestroy() {
    this.sub.unsubscribe();
  }

  applyFilter() {
    const tokenTerm = this.searchToken.trim().replace('#', '');
    this.filteredOrders = this.orders.filter(o => {
      const d = new Date(o.orderDate);
      const yyyy = d.getFullYear();
      const mm = String(d.getMonth() + 1).padStart(2, '0');
      const dd = String(d.getDate()).padStart(2, '0');
      const orderDateStr = `${yyyy}-${mm}-${dd}`;

      const matchesDate = !this.selectedDate || orderDateStr === this.selectedDate;
      const matchesToken = !tokenTerm || String(o.tokenNumber) === tokenTerm;
      return matchesDate && matchesToken;
    });
  }

  clearFilter() {
    this.selectedDate = '';
    this.searchToken = '';
    this.applyFilter();
  }

  getStatusName(status: OrderStatus): string {
    return OrderStatus[status];
  }

  getStatusColor(status: OrderStatus): string {
    switch (status) {
      case OrderStatus.Pending: return 'accent';
      case OrderStatus.Preparing: return 'primary';
      case OrderStatus.OutForDelivery: return 'primary';
      case OrderStatus.Delivered: return 'primary'; // Or custom success class
      case OrderStatus.Cancelled: return 'warn';
      default: return '';
    }
  }
}
