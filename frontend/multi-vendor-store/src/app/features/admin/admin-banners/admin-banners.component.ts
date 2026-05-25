import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar } from '@angular/material/snack-bar';
import { SiteBanner } from '../../../core/models/admin.model';
import { AdminService } from '../../../services/admin.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-admin-banners',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './admin-banners.component.html',
  styleUrl: './admin-banners.component.scss'
})
export class AdminBannersComponent implements OnInit {
  private readonly admin = inject(AdminService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly loading = signal(true);
  readonly banners = signal<SiteBanner[]>([]);
  editingId: string | null = null;
  showForm = false;
  uploading = false;

  readonly form = this.fb.nonNullable.group({
    title: ['', Validators.required],
    subtitle: [''],
    imageUrl: ['', Validators.required],
    linkUrl: [''],
    buttonText: ['Shop now'],
    displayOrder: [0],
    isActive: [true]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.admin.getBanners().subscribe({
      next: (list) => {
        this.banners.set(list);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  openCreate(): void {
    this.editingId = null;
    this.showForm = true;
    this.form.reset({
      title: '',
      subtitle: '',
      imageUrl: '',
      linkUrl: '/products',
      buttonText: 'Shop now',
      displayOrder: this.banners().length,
      isActive: true
    });
  }

  openEdit(b: SiteBanner): void {
    this.editingId = b.id;
    this.showForm = true;
    this.form.patchValue({
      title: b.title,
      subtitle: b.subtitle ?? '',
      imageUrl: b.imageUrl,
      linkUrl: b.linkUrl ?? '',
      buttonText: b.buttonText ?? '',
      displayOrder: b.displayOrder,
      isActive: b.isActive
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.uploading = true;
    this.admin.uploadBannerImage(file).subscribe({
      next: (res) => {
        this.form.patchValue({ imageUrl: res.imageUrl });
        this.uploading = false;
        this.snackBar.open('Image uploaded', 'Close', { duration: 2000 });
      },
      error: () => (this.uploading = false)
    });
  }

  save(): void {
    if (this.form.invalid) return;
    const body = this.form.getRawValue();
    const req = this.editingId
      ? this.admin.updateBanner(this.editingId, body)
      : this.admin.createBanner(body);
    req.subscribe({
      next: () => {
        this.snackBar.open('Banner saved', 'Close', { duration: 3000 });
        this.showForm = false;
        this.load();
      }
    });
  }

  remove(b: SiteBanner): void {
    if (!confirm(`Delete banner "${b.title}"?`)) return;
    this.admin.deleteBanner(b.id).subscribe({
      next: () => {
        this.snackBar.open('Banner deleted', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }
}
