import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTableModule } from '@angular/material/table';
import { ChartConfiguration } from 'chart.js';
import { SellerReports } from '../../../core/models/seller.model';
import { ChartCanvasComponent } from '../../../shared/components/chart-canvas/chart-canvas.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';
import { SellerService } from '../../../services/seller.service';

@Component({
  selector: 'app-vendor-reports',
  standalone: true,
  imports: [
    RouterLink,
    CurrencyPipe,
    DatePipe,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatTableModule,
    ChartCanvasComponent,
    LoadingSpinnerComponent
  ],
  templateUrl: './vendor-reports.component.html',
  styleUrl: './vendor-reports.component.scss'
})
export class VendorReportsComponent implements OnInit {
  private readonly sellerService = inject(SellerService);
  private readonly fb = inject(FormBuilder);

  readonly loading = signal(true);
  readonly reports = signal<SellerReports | null>(null);
  readonly payoutColumns = ['reference', 'amount', 'status', 'requested'];
  readonly topProductColumns = ['product', 'sold', 'revenue', 'stock', 'risk'];
  readonly orderColumns = ['order', 'customer', 'status', 'amount', 'created'];

  readonly filterForm = this.fb.nonNullable.group({
    from: [this.toDateInput(new Date(Date.now() - 29 * 86400000))],
    to: [this.toDateInput(new Date())]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    const { from, to } = this.filterForm.getRawValue();
    this.sellerService.getReports(from, to).subscribe({
      next: (data) => {
        this.reports.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  lineChartConfig = computed<ChartConfiguration>(() => {
    const data = this.reports()?.revenueChart ?? [];
    return {
      type: 'line',
      data: {
        labels: data.map((p) => p.label),
        datasets: [
          {
            label: 'Revenue',
            data: data.map((p) => p.revenue),
            borderColor: '#0f766e',
            backgroundColor: 'rgba(20, 184, 166, 0.14)',
            fill: true,
            tension: 0.35
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { display: false } }
      }
    };
  });

  orderChartConfig = computed<ChartConfiguration>(() => {
    const data = this.reports()?.ordersByStatus ?? [];
    return {
      type: 'doughnut',
      data: {
        labels: data.map((p) => p.label),
        datasets: [
          {
            data: data.map((p) => p.count),
            backgroundColor: ['#14b8a6', '#0f766e', '#0ea5e9', '#f59e0b', '#ef4444', '#64748b']
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { position: 'bottom' } }
      }
    };
  });

  private toDateInput(date: Date): string {
    return date.toISOString().slice(0, 10);
  }
}

