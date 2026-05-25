import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { PaymentRecord } from '../../../core/models/payment.model';
import { PaymentService } from '../../../services/payment.service';
import { EmptyStateComponent } from '../../../shared/components/empty-state/empty-state.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-payments',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    MatCardModule,
    MatChipsModule,
    EmptyStateComponent,
    LoadingSpinnerComponent
  ],
  templateUrl: './payments.component.html',
  styleUrl: './payments.component.scss'
})
export class PaymentsComponent implements OnInit {
  private readonly paymentService = inject(PaymentService);

  readonly loading = signal(true);
  readonly payments = signal<PaymentRecord[]>([]);

  ngOnInit(): void {
    this.paymentService.getMyPayments().subscribe({
      next: (items) => {
        this.payments.set(items);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  statusClass(status: string): string {
    const s = status.toLowerCase();
    if (s === 'captured') return 'bg-green-100 text-green-800';
    if (s === 'failed') return 'bg-red-100 text-red-800';
    if (s === 'refunded') return 'bg-slate-200 text-slate-700';
    if (s === 'pending') return 'bg-amber-100 text-amber-800';
    return 'bg-slate-100 text-slate-700';
  }
}
