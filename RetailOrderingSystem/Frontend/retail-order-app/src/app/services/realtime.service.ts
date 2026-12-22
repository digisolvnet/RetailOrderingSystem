import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class RealtimeService {
  private hubConnection?: signalR.HubConnection;

  public menuUpdated$ = new Subject<void>();
  public ordersUpdated$ = new Subject<void>();
  public currencyUpdated$ = new Subject<string>();

  connect(): void {
    if (this.hubConnection) return;

    const hubUrl = environment.apiUrl.replace(/\/api\/?$/, '') + '/hubs/store';
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(hubUrl)
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('MenuUpdated', () => {
      this.menuUpdated$.next();
    });

    this.hubConnection.on('OrdersUpdated', () => {
      this.ordersUpdated$.next();
    });

    this.hubConnection.on('CurrencyUpdated', (currencyCode: string) => {
      this.currencyUpdated$.next(currencyCode);
    });

    this.hubConnection.start().catch(() => {});
  }
}
