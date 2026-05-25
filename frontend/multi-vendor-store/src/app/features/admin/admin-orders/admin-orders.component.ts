import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { AdminOrderSummary, ORDER_STATUSES } from '../../../core/models/order.model';
import { OrderService } from '../../../services/order.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    ReactiveFormsModule,
    MatCardModule,
    MatTableModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './admin-orders.component.html',
  styleUrl: './admin-orders.component.scss'
})
export class AdminOrdersComponent implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly loading = signal(true);
  readonly orders = signal<AdminOrderSummary[]>([]);
  readonly statuses = ORDER_STATUSES;
  readonly displayedColumns = [
    'orderNumber',
    'customer',
    'seller',
    'status',
    'total',
    'created',
    'actions'
  ];

  readonly filterForm = this.fb.nonNullable.group({
    status: [''],
    searchTerm: ['']
  });

  readonly statusForm = this.fb.nonNullable.group({
    status: ['Processing', []],
    note: ['']
  });

  updatingOrderId: string | null = null;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    const { status, searchTerm } = this.filterForm.getRawValue();
    this.orderService
      .getAdminOrders(1, 50, status || undefined, searchTerm || undefined)
      .subscribe({
        next: (result) => {
          this.orders.set(result.items);
          this.loading.set(false);
        },
        error: () => this.loading.set(false)
      });
  }

  startUpdate(order: AdminOrderSummary): void {
    this.updatingOrderId = order.id;
    this.statusForm.patchValue({ status: order.status, note: '' });
  }

  cancelUpdate(): void {
    this.updatingOrderId = null;
  }

  saveStatus(orderId: string): void {
    const { status, note } = this.statusForm.getRawValue();
    this.orderService.updateAdminOrderStatus(orderId, { status, note: note || null }).subscribe({
      next: () => {
        this.snackBar.open('Order status updated', 'Close', { duration: 3000 });
        this.updatingOrderId = null;
        this.load();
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
}
