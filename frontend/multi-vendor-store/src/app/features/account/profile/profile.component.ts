import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Profile } from '../../../core/models/user.model';
import { resolveAssetUrl } from '../../../core/utils/asset-url';
import { UserService } from '../../../services/user.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss'
})
export class ProfileComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly userService = inject(UserService);
  private readonly snackBar = inject(MatSnackBar);

  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly uploading = signal(false);
  readonly vendorSubmitting = signal(false);
  readonly profile = signal<Profile | null>(null);

  readonly form = this.fb.nonNullable.group({
    firstName: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.required, Validators.maxLength(100)]]
  });

  readonly vendorForm = this.fb.nonNullable.group({
    storeName: ['', [Validators.required, Validators.maxLength(120)]]
  });

  ngOnInit(): void {
    this.userService.getProfile().subscribe({
      next: (p) => {
        this.profile.set(p);
        this.form.patchValue({ firstName: p.firstName, lastName: p.lastName });
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  get avatarUrl(): string | null {
    return resolveAssetUrl(this.profile()?.profileImageUrl);
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    this.uploading.set(true);
    this.userService.uploadProfileImage(file).subscribe({
      next: (result) => {
        this.profile.update((p) => (p ? { ...p, profileImageUrl: result.url } : p));
        this.uploading.set(false);
        this.snackBar.open('Profile photo updated', 'Close', { duration: 3000 });
        input.value = '';
      },
      error: () => this.uploading.set(false)
    });
  }

  save(): void {
    if (this.form.invalid) return;
    this.saving.set(true);
    this.userService.updateProfile(this.form.getRawValue()).subscribe({
      next: (p) => {
        this.profile.set(p);
        this.saving.set(false);
        this.snackBar.open('Profile saved', 'Close', { duration: 3000 });
      },
      error: () => this.saving.set(false)
    });
  }

  isSeller(): boolean {
    return this.profile()?.roles.some((role) => role === 'Seller' || role === 'Vendor') ?? false;
  }

  vendorStatus(): string | null {
    return this.profile()?.sellerStatus ?? null;
  }

  isVendorApproved(): boolean {
    return this.vendorStatus() === 'Approved';
  }

  isVendorPending(): boolean {
    return this.vendorStatus() === 'Pending';
  }

  isVendorRejected(): boolean {
    return this.vendorStatus() === 'Rejected';
  }

  submitVendorRequest(): void {
    if (this.vendorForm.invalid) return;

    this.vendorSubmitting.set(true);
    this.userService.requestVendor(this.vendorForm.getRawValue()).subscribe({
      next: (profile) => {
        this.profile.set(profile);
        this.vendorSubmitting.set(false);
        this.snackBar.open('Vendor request submitted', 'Close', { duration: 3000 });
      },
      error: () => this.vendorSubmitting.set(false)
    });
  }
}
