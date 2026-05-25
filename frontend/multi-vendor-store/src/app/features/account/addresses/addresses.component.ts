import { Component, inject, OnInit, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Address } from '../../../core/models/address.model';
import { AddressService } from '../../../services/address.service';
import { EmptyStateComponent } from '../../../shared/components/empty-state/empty-state.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';
import { AddressFormDialogComponent } from './address-form-dialog.component';

@Component({
  selector: 'app-addresses',
  standalone: true,
  imports: [
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    EmptyStateComponent,
    LoadingSpinnerComponent
  ],
  templateUrl: './addresses.component.html',
  styleUrl: './addresses.component.scss'
})
export class AddressesComponent implements OnInit {
  private readonly addressService = inject(AddressService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);

  readonly loading = signal(true);
  readonly addresses = signal<Address[]>([]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.addressService.getAll().subscribe({
      next: (items) => {
        this.addresses.set(items);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  openForm(address?: Address): void {
    const ref = this.dialog.open(AddressFormDialogComponent, {
      width: '520px',
      maxWidth: '95vw',
      data: { address }
    });

    ref.afterClosed().subscribe((result) => {
      if (!result) return;
      const req$ = address
        ? this.addressService.update(address.id, result)
        : this.addressService.create(result);
      req$.subscribe({
        next: () => {
          this.snackBar.open(address ? 'Address updated' : 'Address added', 'Close', { duration: 3000 });
          this.load();
        }
      });
    });
  }

  setDefault(id: string): void {
    this.addressService.setDefault(id).subscribe(() => this.load());
  }

  delete(id: string): void {
    if (!confirm('Delete this address?')) return;
    this.addressService.delete(id).subscribe(() => {
      this.snackBar.open('Address deleted', 'Close', { duration: 3000 });
      this.load();
    });
  }
}
