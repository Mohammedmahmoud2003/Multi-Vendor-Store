import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { ChartConfiguration } from 'chart.js';
import { ChartCanvasComponent } from '../../../shared/components/chart-canvas/chart-canvas.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';
import { SellerEarnings } from '../../../core/models/seller.model';
import { SellerService } from '../../../services/seller.service';

@Component({
  selector: 'app-vendor-earnings',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, MatCardModule, MatIconModule, ChartCanvasComponent, LoadingSpinnerComponent],
  templateUrl: './vendor-earnings.component.html',
  styleUrl: './vendor-earnings.component.scss'
})
export class VendorEarningsComponent implements OnInit {
  private readonly sellerService = inject(SellerService);

  readonly loading = signal(true);
  readonly earnings = signal<SellerEarnings | null>(null);

  ngOnInit(): void {
    this.sellerService.getEarnings().subscribe({
      next: (data) => {
        this.earnings.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  lineChartConfig = computed<ChartConfiguration>(() => {
    const data = this.earnings()?.revenueChart ?? [];
    return {
      type: 'line',
      data: {
        labels: data.map((p) => p.label),
        datasets: [
          {
            label: 'Revenue',
            data: data.map((p) => p.revenue),
            borderColor: '#0f766e',
            backgroundColor: 'rgba(20, 184, 166, 0.16)',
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
}

