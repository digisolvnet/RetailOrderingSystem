import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CurrencyService {
  private currencySubject = new BehaviorSubject<string>('USD');
  public currencyCode$ = this.currencySubject.asObservable();

  constructor(private http: HttpClient) {}

  get currentCurrency(): string {
    return this.currencySubject.value;
  }

  setLocalCurrency(currencyCode: string): void {
    if (currencyCode) {
      this.currencySubject.next(currencyCode);
    }
  }

  loadCurrency(): void {
    this.http.get<{ currencyCode: string }>(`${environment.apiUrl}/settings/currency`).subscribe({
      next: (res) => {
        if (res?.currencyCode) {
          this.currencySubject.next(res.currencyCode);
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
}
