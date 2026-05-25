import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Subject, takeUntil } from 'rxjs';
import { OrderDetail, OrderSummary } from '../../../core/models/order.model';
import { OrderHubService } from '../../../services/order-hub.service';
import { OrderService } from '../../../services/order.service';
import { EmptyStateComponent } from '../../../shared/components/empty-state/empty-state.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatExpansionModule,
    EmptyStateComponent,
    LoadingSpinnerComponent
  ],
  templateUrl: './orders.component.html',
  styleUrl: './orders.component.scss'
})
export class OrdersComponent implements OnInit, OnDestroy {
  private readonly orderService = inject(OrderService);
  private readonly orderHub = inject(OrderHubService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly destroy$ = new Subject<void>();

  readonly loading = signal(true);
  readonly orders = signal<OrderSummary[]>([]);
  readonly details = signal<Record<string, OrderDetail>>({});
  readonly loadingDetail = signal<string | null>(null);

  ngOnInit(): void {
    this.loadOrders();
    void this.orderHub.connect();

    this.orderHub.orderUpdates$.pipe(takeUntil(this.destroy$)).subscribe((update) => {
      this.snackBar.open(update.message, 'Refresh', { duration: 4000 }).onAction().subscribe(() => {
        this.loadOrders();
      });
      this.orders.update((list) =>
        list.map((o) => (o.id === update.orderId ? { ...o, status: update.status } : o))
      );
    });
  }

  loadOrders(): void {
    this.loading.set(true);
    this.orderService.getMyOrders(1, 20).subscribe({
      next: (result) => {
        this.orders.set(result.items);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  loadDetail(orderId: string): void {
    if (this.details()[orderId]) return;
    this.loadingDetail.set(orderId);
    this.orderService.getById(orderId).subscribe({
      next: (detail) => {
        this.details.update((d) => ({ ...d, [orderId]: detail }));
        this.loadingDetail.set(null);
      },
      error: () => this.loadingDetail.set(null)
    });
  }

  statusClass(status: string): string {
    const map: Record<string, string> = {
      Delivered: 'bg-green-100 text-green-800',
      Shipped: 'bg-blue-100 text-blue-800',
      Processing: 'bg-indigo-100 text-indigo-800',
      Cancelled: 'bg-red-100 text-red-800',
      Pending: 'bg-amber-100 text-amber-800'
    };
    return map[status] ?? 'bg-slate-100 text-slate-700';
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
