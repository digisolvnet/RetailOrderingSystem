import { Pipe, PipeTransform } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { CurrencyService } from '../services/currency.service';

@Pipe({
  name: 'storeCurrency',
  standalone: true,
  pure: false
})
export class StoreCurrencyPipe implements PipeTransform {
  private currencyPipe = new CurrencyPipe('en-US');

  constructor(private currencyService: CurrencyService) {}

  transform(value: number | string | null | undefined): string | null {
    if (value === null || value === undefined || value === '') return null;
    const code = this.currencyService.currentCurrency || 'USD';
    return this.currencyPipe.transform(value, code, 'symbol', '1.2-2');
  }
}
