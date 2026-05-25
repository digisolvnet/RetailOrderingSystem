import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { OrderService } from '../../../services/order.service';
import { Order, OrderStatus } from '../../../models/order.model';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule, MatSelectModule, MatSnackBarModule, FormsModule],
  templateUrl: './orders.component.html',
  styleUrls: ['./orders.component.css']
})
export class OrdersComponent implements OnInit {
  orders: Order[] = [];
  displayedColumns: string[] = ['id', 'date', 'amount', 'items', 'status'];
  
  statusList = [
    { value: OrderStatus.Pending, name: 'Pending' },
    { value: OrderStatus.Preparing, name: 'Preparing' },
    { value: OrderStatus.OutForDelivery, name: 'OutForDelivery' },
    { value: OrderStatus.Delivered, name: 'Delivered' },
    { value: OrderStatus.Cancelled, name: 'Cancelled' }
  ];

  constructor(private orderService: OrderService, private snackBar: MatSnackBar) {}

  ngOnInit() {
    this.loadOrders();
  }

  loadOrders() {
    this.orderService.getAllOrders().subscribe(data => {
      this.orders = data;
    });
  }

  updateStatus(orderId: number, newStatus: number) {
    this.orderService.updateOrderStatus(orderId, newStatus as OrderStatus).subscribe({
      next: () => {
        this.snackBar.open(`Order #${orderId} status updated successfully`, 'Close', { duration: 3000 });
      },
      error: () => {
        this.snackBar.open(`Failed to update status for Order #${orderId}`, 'Close', { duration: 3000 });
        this.loadOrders(); // reload to revert local change
      }
    });
  }
}
