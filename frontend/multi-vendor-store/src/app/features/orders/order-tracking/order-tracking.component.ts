import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Subject, takeUntil } from 'rxjs';
import { OrderTracking } from '../../../core/models/order.model';
import { OrderHubService } from '../../../services/order-hub.service';
import { OrderService } from '../../../services/order.service';
import { OrderStatusStepperComponent } from '../../../shared/components/order-status-stepper/order-status-stepper.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-order-tracking',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    OrderStatusStepperComponent,
    LoadingSpinnerComponent
  ],
  templateUrl: './order-tracking.component.html',
  styleUrl: './order-tracking.component.scss'
})
export class OrderTrackingComponent implements OnInit, OnDestroy {
  private readonly route = inject(ActivatedRoute);
  private readonly orderService = inject(OrderService);
  private readonly orderHub = inject(OrderHubService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly destroy$ = new Subject<void>();

  readonly loading = signal(true);
  readonly tracking = signal<OrderTracking | null>(null);
  readonly orderId = signal('');

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id') ?? '';
    this.orderId.set(id);
    this.load(id);

    void this.orderHub.connect().then(() => this.orderHub.subscribeToOrder(id));

    this.orderHub.orderUpdates$.pipe(takeUntil(this.destroy$)).subscribe((update) => {
      if (update.orderId === id) {
        this.snackBar.open(update.message, 'View', { duration: 5000 });
        this.load(id);
      }
    });
  }

  load(id: string): void {
    this.loading.set(true);
    this.orderService.track(id).subscribe({
      next: (data) => {
        this.tracking.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  canCancel(): boolean {
    const status = this.tracking()?.status;
    return status === 'Pending' || status === 'Processing' || status === 'Confirmed';
  }

  cancelOrder(): void {
    const id = this.orderId();
    this.orderService.cancel(id, { reason: 'Cancelled by customer' }).subscribe({
      next: () => {
        this.snackBar.open('Order cancelled', 'Close', { duration: 3000 });
        this.load(id);
      }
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
