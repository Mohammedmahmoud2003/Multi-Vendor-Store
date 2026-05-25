import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { SellerPayoutSummary, SELLER_PAYOUT_METHODS, SELLER_PAYOUT_STATUSES } from '../../../core/models/seller.model';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';
import { SellerService } from '../../../services/seller.service';

@Component({
  selector: 'app-vendor-payouts',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatSelectModule,
    MatTableModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './vendor-payouts.component.html',
  styleUrl: './vendor-payouts.component.scss'
})
export class VendorPayoutsComponent implements OnInit {
  private readonly sellerService = inject(SellerService);
  private readonly fb = inject(FormBuilder);
  private readonly snackBar = inject(MatSnackBar);

  readonly loading = signal(true);
  readonly submitting = signal(false);
  readonly payouts = signal<SellerPayoutSummary[]>([]);
  readonly availableBalance = signal(0);
  readonly statuses = SELLER_PAYOUT_STATUSES;
  readonly methods = SELLER_PAYOUT_METHODS;
  readonly displayedColumns = ['reference', 'amount', 'method', 'status', 'requested'];

  readonly filterForm = this.fb.nonNullable.group({
    status: ['']
  });

  readonly payoutForm = this.fb.nonNullable.group({
    amount: [0, [Validators.required, Validators.min(1)]],
    method: ['BankTransfer', Validators.required],
    note: [''],
    currency: ['USD', Validators.required]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.sellerService.getEarnings().subscribe({
      next: (earnings) => this.availableBalance.set(earnings.availableBalance),
      error: () => this.availableBalance.set(0)
    });

    this.sellerService.getPayouts(1, 100, this.filterForm.controls.status.value || undefined).subscribe({
      next: (result) => {
        this.payouts.set(result.items);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  submit(): void {
    if (this.payoutForm.invalid) return;
    this.submitting.set(true);

    this.sellerService.requestPayout(this.payoutForm.getRawValue()).subscribe({
      next: (result) => {
        this.submitting.set(false);
        this.availableBalance.set(result.availableBalance);
        this.snackBar.open('Payout request submitted', 'Close', { duration: 3000 });
        this.payoutForm.patchValue({ amount: 0, note: '' });
        this.load();
      },
      error: () => this.submitting.set(false)
    });
  }

  statusClass(status: string): string {
    const map: Record<string, string> = {
      Pending: 'bg-amber-100 text-amber-800',
      Approved: 'bg-sky-100 text-sky-800',
      Processing: 'bg-indigo-100 text-indigo-800',
      Paid: 'bg-emerald-100 text-emerald-800',
      Rejected: 'bg-rose-100 text-rose-800',
      Cancelled: 'bg-slate-200 text-slate-700',
      Failed: 'bg-rose-100 text-rose-800'
    };
    return map[status] ?? 'bg-slate-100 text-slate-700';
  }
}
