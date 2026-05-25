import { CurrencyPipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { CheckoutPreview } from '../../../core/models/checkout.model';

@Component({
  selector: 'app-order-summary',
  standalone: true,
  imports: [CurrencyPipe, MatCardModule],
  templateUrl: './order-summary.component.html',
  styleUrl: './order-summary.component.scss'
})
export class OrderSummaryComponent {
  readonly preview = input.required<CheckoutPreview>();
  readonly title = input('Order summary');
  readonly showItems = input(true);
}
