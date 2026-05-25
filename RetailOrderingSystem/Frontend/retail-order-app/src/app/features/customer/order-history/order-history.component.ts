import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { OrderService } from '../../../services/order.service';
import { AuthService } from '../../../services/auth.service';
import { Order, OrderStatus } from '../../../models/order.model';

@Component({
  selector: 'app-order-history',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule, MatChipsModule],
  templateUrl: './order-history.component.html',
  styleUrls: ['./order-history.component.css']
})
export class OrderHistoryComponent implements OnInit {
  orders: Order[] = [];
  displayedColumns: string[] = ['id', 'date', 'amount', 'status', 'items'];
  OrderStatus = OrderStatus;

  constructor(private orderService: OrderService, private authService: AuthService) {}

  ngOnInit() {
    const user = this.authService.currentUserValue;
    if (user) {
      this.orderService.getOrdersForUser(user.id).subscribe(data => {
        this.orders = data;
      });
    }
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
