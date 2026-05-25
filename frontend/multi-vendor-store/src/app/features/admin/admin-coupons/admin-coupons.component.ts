import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { PromoCoupon } from '../../../core/models/admin.model';
import { AdminService } from '../../../services/admin.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-admin-coupons',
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
    MatCheckboxModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './admin-coupons.component.html',
  styleUrl: './admin-coupons.component.scss'
})
export class AdminCouponsComponent implements OnInit {
  private readonly admin = inject(AdminService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly loading = signal(true);
  readonly coupons = signal<PromoCoupon[]>([]);
  readonly displayedColumns = ['code', 'name', 'discount', 'usage', 'valid', 'active', 'actions'];
  editingId: string | null = null;
  showForm = false;

  readonly filterForm = this.fb.nonNullable.group({ searchTerm: [''], isActive: [''] });

  readonly couponForm = this.fb.nonNullable.group({
    code: ['', Validators.required],
    name: ['', Validators.required],
    description: [''],
    discountType: ['Percentage', Validators.required],
    discountValue: [10, [Validators.required, Validators.min(0)]],
    minimumOrderAmount: [null as number | null],
    maximumDiscountAmount: [null as number | null],
    usageLimit: [null as number | null],
    validFrom: [new Date().toISOString().slice(0, 16), Validators.required],
    validTo: [new Date(Date.now() + 90 * 86400000).toISOString().slice(0, 16), Validators.required],
    isActive: [true]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    const { searchTerm, isActive } = this.filterForm.getRawValue();
    const activeFilter = isActive === '' ? undefined : isActive === 'true';
    this.admin.getCoupons(1, 50, activeFilter, searchTerm || undefined).subscribe({
      next: (r) => {
        this.coupons.set(r.items);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  openCreate(): void {
    this.editingId = null;
    this.showForm = true;
    this.couponForm.reset({
      code: '',
      name: '',
      description: '',
      discountType: 'Percentage',
      discountValue: 10,
      minimumOrderAmount: null,
      maximumDiscountAmount: null,
      usageLimit: null,
      validFrom: new Date().toISOString().slice(0, 16),
      validTo: new Date(Date.now() + 90 * 86400000).toISOString().slice(0, 16),
      isActive: true
    });
  }

  openEdit(c: PromoCoupon): void {
    this.editingId = c.id;
    this.showForm = true;
    this.couponForm.patchValue({
      code: c.code,
      name: c.name,
      description: c.description ?? '',
      discountType: c.discountType,
      discountValue: c.discountValue,
      minimumOrderAmount: c.minimumOrderAmount ?? null,
      maximumDiscountAmount: c.maximumDiscountAmount ?? null,
      usageLimit: c.usageLimit ?? null,
      validFrom: c.validFrom.slice(0, 16),
      validTo: c.validTo.slice(0, 16),
      isActive: c.isActive
    });
    this.couponForm.controls.code.disable();
  }

  save(): void {
    if (this.couponForm.invalid) return;
    const raw = this.couponForm.getRawValue();
    const body = {
      ...raw,
      validFrom: new Date(raw.validFrom).toISOString(),
      validTo: new Date(raw.validTo).toISOString()
    };

    const req = this.editingId
      ? this.admin.updateCoupon(this.editingId, body)
      : this.admin.createCoupon(body);

    req.subscribe({
      next: () => {
        this.snackBar.open('Coupon saved', 'Close', { duration: 3000 });
        this.showForm = false;
        this.couponForm.controls.code.enable();
        this.load();
      }
    });
  }

  remove(c: PromoCoupon): void {
    if (!confirm(`Delete coupon ${c.code}?`)) return;
    this.admin.deleteCoupon(c.id).subscribe({
      next: () => {
        this.snackBar.open('Coupon deleted', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }
}
