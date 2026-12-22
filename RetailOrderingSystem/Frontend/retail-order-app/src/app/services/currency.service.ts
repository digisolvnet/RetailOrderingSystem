import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';

export interface StoreInstance {
  storeKey: string;
  shopName: string;
  currencyCode: string;
  database: string;
  webUrl: string;
  apiUrl: string;
}

@Injectable({
  providedIn: 'root'
})
export class CurrencyService {
  private currencySubject = new BehaviorSubject<string>('USD');
  public currencyCode$ = this.currencySubject.asObservable();
  private shopNameSubject = new BehaviorSubject<string>('RetailOrder');
  public shopName$ = this.shopNameSubject.asObservable();

  constructor(private http: HttpClient) {}

  get currentCurrency(): string {
    return this.currencySubject.value;
  }

  get currentShopName(): string {
    return this.shopNameSubject.value;
  }

  setLocalCurrency(currencyCode: string): void {
    if (currencyCode) {
      this.currencySubject.next(currencyCode);
    }
  }

  loadCurrency(): void {
    this.http.get<{ shopName?: string; currencyCode: string }>(`${environment.apiUrl}/settings`).subscribe({
      next: (res) => {
        if (res?.currencyCode) {
          this.currencySubject.next(res.currencyCode);
        }
        if (res?.shopName) {
          this.shopNameSubject.next(res.shopName);
        }
      },
      error: () => {}
    });
  }

  updateCurrency(currencyCode: string): Observable<{ currencyCode: string }> {
    return this.http
      .put<{ currencyCode: string }>(`${environment.apiUrl}/settings/currency`, { currencyCode })
      .pipe(
        tap((res) => {
          if (res?.currencyCode) {
            this.currencySubject.next(res.currencyCode);
          }
        })
      );
  }

  getStoreInstances(): Observable<StoreInstance[]> {
    return this.http.get<StoreInstance[]>(`${environment.apiUrl}/settings/instances`);
  }

  createStoreInstance(payload: {
    shopName: string;
    storeKey: string;
    currencyCode: string;
    apiPort: number;
    webPort: number;
    domain?: string;
    autoStart?: boolean;
  }): Observable<StoreInstance> {
    return this.http.post<StoreInstance>(`${environment.apiUrl}/settings/instances`, payload);
  }

  deployStoreInstance(storeKey: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${environment.apiUrl}/settings/instances/${storeKey}/deploy`, {});
  }
}
