import { Component, OnInit } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterOutlet } from '@angular/router';
import { HeaderComponent } from './layout/header/header.component';
import { CurrencyService } from './services/currency.service';
import { RealtimeService } from './services/realtime.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, HeaderComponent],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'retail-order-app';

  constructor(
    private currencyService: CurrencyService,
    private realtimeService: RealtimeService,
    private titleService: Title
  ) {}

  ngOnInit() {
    this.currencyService.loadCurrency();
    this.currencyService.shopName$.subscribe(name => {
      if (name) {
        this.titleService.setTitle(name);
      }
    });
    this.realtimeService.connect();
    this.realtimeService.currencyUpdated$.subscribe(code => {
      this.currencyService.setLocalCurrency(code);
    });
  }
}
