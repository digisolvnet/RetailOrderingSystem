import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { OrderService } from '../../../services/order.service';
import { RealtimeService } from '../../../services/realtime.service';
import { Order, OrderStatus } from '../../../models/order.model';
import { FormsModule } from '@angular/forms';
import { StoreCurrencyPipe } from '../../../pipes/store-currency.pipe';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule, MatSelectModule, MatSnackBarModule, MatFormFieldModule, MatInputModule, MatButtonModule, FormsModule, StoreCurrencyPipe],
  templateUrl: './orders.component.html',
  styleUrls: ['./orders.component.css']
})
export class OrdersComponent implements OnInit, OnDestroy {
  orders: Order[] = [];
  filteredOrders: Order[] = [];
  displayedColumns: string[] = ['tokenNumber', 'date', 'amount', 'items', 'status'];
  selectedDate = '';
  searchToken = '';
  private sub = new Subscription();
  
  statusList = [
    { value: OrderStatus.Pending, name: 'Pending' },
    { value: OrderStatus.Preparing, name: 'Preparing' },
    { value: OrderStatus.OutForDelivery, name: 'OutForDelivery' },
    { value: OrderStatus.Delivered, name: 'Delivered' },
    { value: OrderStatus.Cancelled, name: 'Cancelled' }
  ];

  constructor(
    private orderService: OrderService,
    private realtimeService: RealtimeService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    this.loadOrders();
    this.sub.add(
      this.realtimeService.ordersUpdated$.subscribe(() => {
        this.loadOrders();
      })
    );
  }

  ngOnDestroy() {
    this.sub.unsubscribe();
  }

  loadOrders() {
    this.orderService.getAllOrders().subscribe(data => {
      this.orders = data;
      this.applyFilter();
    });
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
