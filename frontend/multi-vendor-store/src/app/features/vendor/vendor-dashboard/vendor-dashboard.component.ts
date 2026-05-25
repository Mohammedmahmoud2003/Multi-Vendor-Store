import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { ChartConfiguration } from 'chart.js';
import { SellerDashboard, SELLER_PAYOUT_STATUSES } from '../../../core/models/seller.model';
import { ChartCanvasComponent } from '../../../shared/components/chart-canvas/chart-canvas.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';
import { SellerService } from '../../../services/seller.service';

@Component({
  selector: 'app-vendor-dashboard',
  standalone: true,
  imports: [
    RouterLink,
    CurrencyPipe,
    DatePipe,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatTableModule,
    ChartCanvasComponent,
    LoadingSpinnerComponent
  ],
  templateUrl: './vendor-dashboard.component.html',
  styleUrl: './vendor-dashboard.component.scss'
})
export class VendorDashboardComponent implements OnInit {
  private readonly sellerService = inject(SellerService);

  readonly loading = signal(true);
  readonly dashboard = signal<SellerDashboard | null>(null);
  readonly payoutStatuses = SELLER_PAYOUT_STATUSES;
  readonly topProductColumns = ['product', 'sold', 'revenue', 'stock', 'risk'];
  readonly recentOrderColumns = ['order', 'customer', 'status', 'amount', 'created'];

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.sellerService.getDashboard().subscribe({
      next: (data) => {
        this.dashboard.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  lineChartConfig = computed<ChartConfiguration>(() => {
    const data = this.dashboard()?.revenueChart ?? [];
    return {
      type: 'line',
      data: {
        labels: data.map((p) => p.label),
        datasets: [
          {
            label: 'Revenue',
            data: data.map((p) => p.revenue),
            borderColor: '#0f766e',
            backgroundColor: 'rgba(13, 148, 136, 0.18)',
            fill: true,
            tension: 0.35
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false }
        },
        scales: {
          y: { grid: { color: 'rgba(148, 163, 184, 0.15)' } },
          x: { grid: { display: false } }
        }
      }
    };
  });

  doughnutChartConfig = computed<ChartConfiguration>(() => {
    const data = this.dashboard()?.ordersByStatus ?? [];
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
        plugins: {
          legend: { position: 'bottom' }
        }
      }
    };
  });

  statusClass(status: string): string {
    const map: Record<string, string> = {
      Delivered: 'bg-emerald-100 text-emerald-800',
      Shipped: 'bg-sky-100 text-sky-800',
      Processing: 'bg-indigo-100 text-indigo-800',
      Pending: 'bg-amber-100 text-amber-800',
      Cancelled: 'bg-rose-100 text-rose-800',
      Paid: 'bg-emerald-100 text-emerald-800',
      Rejected: 'bg-slate-200 text-slate-700',
      Failed: 'bg-rose-100 text-rose-800'
    };
    return map[status] ?? 'bg-slate-100 text-slate-700';
  }

  payoutClass(status: string): string {
    return this.statusClass(status);
  }

  approvalMessage(): string {
    const dashboard = this.dashboard();
    if (!dashboard) return '';
    if (!dashboard.isActive) return 'Your seller account is currently inactive.';
    if (!dashboard.isApproved) return 'Your seller account is awaiting approval. You can still manage your catalog.';
    return 'Your store is approved and ready to sell.';
  }
}

