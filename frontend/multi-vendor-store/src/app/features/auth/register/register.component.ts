import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly loading = signal(false);
  readonly confirmationSent = signal(false);
  readonly roles = ['Customer', 'Seller'];

  readonly form = this.fb.nonNullable.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    role: ['Customer', Validators.required],
    storeName: ['']
  });

  constructor() {
    const requestedRole = this.route.snapshot.queryParamMap.get('role')?.toLowerCase();
    if (requestedRole === 'seller' || requestedRole === 'vendor') {
      this.form.controls.role.setValue('Seller');
    }
  }

  submit(): void {
    if (this.form.invalid) return;
    const value = this.form.getRawValue();
    if (value.role === 'Seller' && !value.storeName) {
      this.form.controls.storeName.setErrors({ required: true });
      return;
    }
    const payload = {
      ...value,
      role: value.role === 'Seller' ? 'Seller' : value.role
    };

    this.loading.set(true);
    this.auth.register(payload).subscribe({
      next: (res) => {
        this.loading.set(false);
        if (res.requiresEmailConfirmation) {
          this.confirmationSent.set(true);
        } else {
          void this.router.navigate(['/']);
        }
      },
      error: () => this.loading.set(false)
    });
  }

  isSeller(): boolean {
    return this.form.controls.role.value === 'Seller';
  }

  isVendorApplication(): boolean {
    return this.isSeller();
  }
}
