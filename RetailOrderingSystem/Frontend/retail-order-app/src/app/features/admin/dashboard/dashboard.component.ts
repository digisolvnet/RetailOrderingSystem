import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { OrderService } from '../../../services/order.service';
import { Order } from '../../../models/order.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  orders: Order[] = [];
  totalRevenue: number = 0;
  totalOrders: number = 0;
  displayedColumns: string[] = ['id', 'date', 'amount', 'status'];

  constructor(private orderService: OrderService) {}

  ngOnInit() {
    this.orderService.getAllOrders().subscribe(data => {
      this.orders = data;
      this.totalOrders = data.length;
      this.totalRevenue = data.reduce((acc, order) => acc + order.totalAmount, 0);
    });
  }
}
