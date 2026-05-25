import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ChartConfiguration } from 'chart.js';
import { AdminAnalyticsOverview } from '../../../core/models/admin.model';
import { AdminService } from '../../../services/admin.service';
import { ChartCanvasComponent } from '../../../shared/components/chart-canvas/chart-canvas.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CurrencyPipe, DecimalPipe, ChartCanvasComponent, LoadingSpinnerComponent],
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.scss'
})
export class AdminDashboardComponent implements OnInit {
  private readonly admin = inject(AdminService);

  readonly loading = signal(true);
  readonly data = signal<AdminAnalyticsOverview | null>(null);

  readonly revenueChartConfig = computed<ChartConfiguration>(() => {
    const d = this.data();
    return {
      type: 'bar',
      data: {
        labels: d?.revenueChart.map((p) => p.label) ?? [],
        datasets: [
          {
            label: 'Revenue',
            data: d?.revenueChart.map((p) => p.revenue) ?? [],
            backgroundColor: 'rgba(79, 70, 229, 0.7)',
            borderRadius: 6
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { display: false } },
        scales: {
          y: { beginAtZero: true, ticks: { callback: (v) => `$${v}` } }
        }
      }
    };
  });

  readonly ordersChartConfig = computed<ChartConfiguration>(() => {
    const d = this.data();
    const colors = ['#f59e0b', '#6366f1', '#3b82f6', '#22c55e', '#ef4444', '#94a3b8'];
    return {
      type: 'doughnut',
      data: {
        labels: d?.ordersByStatus.map((s) => s.status) ?? [],
        datasets: [
          {
            data: d?.ordersByStatus.map((s) => s.count) ?? [],
            backgroundColor: colors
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

  ngOnInit(): void {
    this.admin.getAnalytics().subscribe({
      next: (overview) => {
        this.data.set(overview);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
