import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Order, CreateOrder, OrderStatus } from '../models/order.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  constructor(private http: HttpClient) { }

  createOrder(order: CreateOrder): Observable<Order> {
    return this.http.post<Order>(`${environment.apiUrl}/orders`, order);
  }

  getOrderById(id: number): Observable<Order> {
    return this.http.get<Order>(`${environment.apiUrl}/orders/${id}`);
  }

  getOrdersForUser(userId: number): Observable<Order[]> {
    return this.http.get<Order[]>(`${environment.apiUrl}/orders/user/${userId}`);
  }

  getAllOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(`${environment.apiUrl}/orders`);
  }

  updateOrderStatus(id: number, status: OrderStatus): Observable<any> {
    return this.http.put(`${environment.apiUrl}/orders/${id}/status`, status, { headers: { 'Content-Type': 'application/json' } });
  }
}
