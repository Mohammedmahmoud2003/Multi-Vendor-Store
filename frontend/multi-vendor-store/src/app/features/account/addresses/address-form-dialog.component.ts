import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { Address, CreateAddressRequest } from '../../../core/models/address.model';

export interface AddressFormDialogData {
  address?: Address;
}

@Component({
  selector: 'app-address-form-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCheckboxModule
  ],
  template: `
    <h2 mat-dialog-title>{{ data.address ? 'Edit address' : 'Add address' }}</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="grid grid-cols-1 sm:grid-cols-2 gap-3 min-w-[280px] sm:min-w-[480px] pt-2">
        <mat-form-field appearance="outline" class="sm:col-span-2">
          <mat-label>Label</mat-label>
          <input matInput formControlName="label" placeholder="Home, Office..." />
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>Type</mat-label>
          <mat-select formControlName="addressType">
            <mat-option value="Shipping">Shipping</mat-option>
            <mat-option value="Billing">Billing</mat-option>
          </mat-select>
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>Phone</mat-label>
          <input matInput formControlName="phoneNumber" />
        </mat-form-field>
        <mat-form-field appearance="outline" class="sm:col-span-2">
          <mat-label>Street</mat-label>
          <input matInput formControlName="street" />
        </mat-form-field>
        <mat-form-field appearance="outline" class="sm:col-span-2">
          <mat-label>Street 2</mat-label>
          <input matInput formControlName="street2" />
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>City</mat-label>
          <input matInput formControlName="city" />
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>State</mat-label>
          <input matInput formControlName="state" />
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>Country</mat-label>
          <input matInput formControlName="country" />
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>Postal code</mat-label>
          <input matInput formControlName="postalCode" />
        </mat-form-field>
        <mat-checkbox formControlName="isDefault" class="sm:col-span-2">Set as default</mat-checkbox>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancel</button>
      <button mat-flat-button color="primary" [disabled]="form.invalid" (click)="submit()">Save</button>
    </mat-dialog-actions>
  `
})
export class AddressFormDialogComponent {
  readonly data = inject<AddressFormDialogData>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<AddressFormDialogComponent, CreateAddressRequest>);
  private readonly fb = inject(FormBuilder);

  readonly form = this.fb.nonNullable.group({
    label: ['', Validators.required],
    addressType: ['Shipping', Validators.required],
    street: ['', Validators.required],
    street2: [''],
    city: ['', Validators.required],
    state: ['', Validators.required],
    country: ['', Validators.required],
    postalCode: ['', Validators.required],
    phoneNumber: [''],
    isDefault: [false]
  });

  constructor() {
    const a = this.data.address;
    if (a) {
      this.form.patchValue({
        label: a.label,
        addressType: a.addressType,
        street: a.street,
        street2: a.street2 ?? '',
        city: a.city,
        state: a.state,
        country: a.country,
        postalCode: a.postalCode,
        phoneNumber: a.phoneNumber ?? '',
        isDefault: a.isDefault
      });
    }
  }

  submit(): void {
    if (this.form.valid) {
      this.dialogRef.close(this.form.getRawValue());
    }
  }
}
