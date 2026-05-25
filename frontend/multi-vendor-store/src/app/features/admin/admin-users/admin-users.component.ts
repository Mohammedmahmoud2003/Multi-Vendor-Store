import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { AdminUser } from '../../../core/models/admin.model';
import { AdminService } from '../../../services/admin.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [
    DatePipe,
    ReactiveFormsModule,
    MatCardModule,
    MatTableModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatIconModule,
    MatChipsModule,
    MatPaginatorModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './admin-users.component.html',
  styleUrl: './admin-users.component.scss'
})
export class AdminUsersComponent implements OnInit {
  private readonly admin = inject(AdminService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly loading = signal(true);
  readonly users = signal<AdminUser[]>([]);
  readonly totalCount = signal(0);
  readonly pageIndex = signal(0);
  readonly pageSize = signal(15);

  readonly displayedColumns = ['name', 'email', 'roles', 'seller', 'status', 'created', 'actions'];

  readonly filterForm = this.fb.nonNullable.group({
    searchTerm: [''],
    role: [''],
    includeDeleted: [false]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    const { searchTerm, role, includeDeleted } = this.filterForm.getRawValue();
    this.admin
      .getUsers(
        this.pageIndex() + 1,
        this.pageSize(),
        role || undefined,
        searchTerm || undefined,
        includeDeleted
      )
      .subscribe({
        next: (result) => {
          this.users.set(result.items);
          this.totalCount.set(result.totalCount);
          this.loading.set(false);
        },
        error: () => this.loading.set(false)
      });
  }

  isSeller(user: AdminUser): boolean {
    return user.roles.some((role) => role.toLowerCase() === 'seller') || !!user.sellerStoreName;
  }

  sellerStatusLabel(user: AdminUser): string {
    const status = user.sellerStatus?.toLowerCase();
    if (status === 'approved') return 'Approved';
    if (status === 'rejected') return 'Rejected';
    if (status === 'pending') return 'Pending';
    return 'N/A';
  }

  sellerStatusClass(user: AdminUser): string {
    const status = user.sellerStatus?.toLowerCase();
    if (status === 'approved') return 'bg-green-100 text-green-800';
    if (status === 'rejected') return 'bg-red-100 text-red-800';
    if (status === 'pending') return 'bg-amber-100 text-amber-800';
    return 'bg-slate-100 text-slate-600';
  }

  onPage(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.load();
  }

  restrict(user: AdminUser): void {
    this.admin.restrictUser(user.id).subscribe({
      next: () => {
        this.snackBar.open('User restricted', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }

  unrestrict(user: AdminUser): void {
    this.admin.unrestrictUser(user.id).subscribe({
      next: () => {
        this.snackBar.open('User unrestricted', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }

  softDelete(user: AdminUser): void {
    if (!confirm(`Delete ${user.email}?`)) return;
    this.admin.deleteUser(user.id).subscribe({
      next: () => {
        this.snackBar.open('User deleted', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }

  approveSeller(user: AdminUser): void {
    this.admin.approveSeller(user.id).subscribe({
      next: () => {
        this.snackBar.open('Seller approved', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }

  rejectSeller(user: AdminUser): void {
    if (!confirm(`Reject vendor request for ${user.email}?`)) return;
    this.admin.rejectSeller(user.id).subscribe({
      next: () => {
        this.snackBar.open('Seller rejected', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }

  restore(user: AdminUser): void {
    this.admin.restoreUser(user.id).subscribe({
      next: () => {
        this.snackBar.open('User restored', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }

  statusLabel(user: AdminUser): string {
    if (user.isDeleted) return 'Deleted';
    if (user.isLockedOut || !user.isActive) return 'Restricted';
    return 'Active';
  }

  statusClass(user: AdminUser): string {
    if (user.isDeleted) return 'bg-slate-200 text-slate-600';
    if (user.isLockedOut || !user.isActive) return 'bg-red-100 text-red-800';
    return 'bg-green-100 text-green-800';
  }
}
