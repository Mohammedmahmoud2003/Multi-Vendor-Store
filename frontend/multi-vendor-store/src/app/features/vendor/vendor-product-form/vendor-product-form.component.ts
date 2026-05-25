import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CategoryTree } from '../../../core/models/category.model';
import {
  CreateProductRequest,
  ProductDetail,
  UpdateProductRequest
} from '../../../core/models/product.model';
import { resolveAssetUrl } from '../../../core/utils/asset-url';
import { AuthService } from '../../../services/auth.service';
import { CategoryService } from '../../../services/category.service';
import { ProductService } from '../../../services/product.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-vendor-product-form',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatCheckboxModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './vendor-product-form.component.html',
  styleUrl: './vendor-product-form.component.scss'
})
export class VendorProductFormComponent implements OnInit, OnDestroy {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly snackBar = inject(MatSnackBar);
  readonly auth = inject(AuthService);

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly uploading = signal(false);
  readonly categories = signal<CategoryTree[]>([]);
  readonly product = signal<ProductDetail | null>(null);
  readonly selectedImagePreviewUrl = signal<string | null>(null);
  readonly selectedImageName = signal<string | null>(null);

  readonly productId = this.route.snapshot.paramMap.get('id');
  readonly isEdit = this.productId !== null && this.productId !== 'new';
  private pendingImageFile: File | null = null;

  readonly form = this.fb.nonNullable.group({
    categoryId: ['', Validators.required],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    shortDescription: [''],
    description: [''],
    sku: ['', [Validators.required, Validators.maxLength(50)]],
    price: [0, [Validators.required, Validators.min(0.01)]],
    compareAtPrice: [null as number | null],
    stockQuantity: [0, [Validators.required, Validators.min(0)]],
    lowStockThreshold: [5, [Validators.min(0)]],
    isActive: [true],
    isFeatured: [false],
    specifications: this.fb.array([] as ReturnType<typeof this.createSpecGroup>[])
  });

  ngOnInit(): void {
    this.categoryService.getTree(false).subscribe({
      next: (tree) => this.categories.set(tree)
    });

    if (this.isEdit && this.productId) {
      this.loading.set(true);
      this.productService.getForManagement(this.productId).subscribe({
        next: (p) => {
          this.product.set(p);
          this.patchForm(p);
          this.loading.set(false);
        },
        error: () => this.loading.set(false)
      });
    }
  }

  get specifications(): FormArray {
    return this.form.controls.specifications;
  }

  flatCategories(): { id: string; label: string }[] {
    const result: { id: string; label: string }[] = [];
    const walk = (nodes: CategoryTree[], prefix = '') => {
      for (const n of nodes) {
        result.push({ id: n.id, label: `${prefix}${n.name}` });
        if (n.subCategories?.length) walk(n.subCategories, `${prefix}  `);
      }
    };
    walk(this.categories());
    return result;
  }

  addSpec(name = '', value = ''): void {
    this.specifications.push(this.createSpecGroup(name, value, this.specifications.length));
  }

  removeSpec(index: number): void {
    this.specifications.removeAt(index);
  }

  save(): void {
    if (this.form.invalid) return;
    this.saving.set(true);
    const raw = this.form.getRawValue();

    if (this.isEdit && this.productId) {
      const request: UpdateProductRequest = {
        categoryId: raw.categoryId,
        name: raw.name,
        shortDescription: raw.shortDescription || undefined,
        description: raw.description || undefined,
        sku: raw.sku,
        price: raw.price,
        compareAtPrice: raw.compareAtPrice ?? undefined,
        stockQuantity: raw.stockQuantity,
        lowStockThreshold: raw.lowStockThreshold,
        isActive: raw.isActive,
        isFeatured: raw.isFeatured,
        specifications: raw.specifications.map((s, i) => ({
          name: s.name,
          value: s.value,
          displayOrder: i
        }))
      };
      this.productService.update(this.productId, request).subscribe({
        next: (p) => {
          this.product.set(p);
          this.saving.set(false);
          this.snackBar.open('Product saved', 'Close', { duration: 3000 });
        },
        error: () => this.saving.set(false)
      });
    } else {
      const request: CreateProductRequest = {
        categoryId: raw.categoryId,
        name: raw.name,
        shortDescription: raw.shortDescription || undefined,
        description: raw.description || undefined,
        sku: raw.sku,
        price: raw.price,
        compareAtPrice: raw.compareAtPrice ?? undefined,
        stockQuantity: raw.stockQuantity,
        lowStockThreshold: raw.lowStockThreshold,
        isFeatured: raw.isFeatured,
        specifications: raw.specifications.map((s, i) => ({
          name: s.name,
          value: s.value,
          displayOrder: i
        }))
      };
      this.productService.create(request).subscribe({
        next: (p) => {
          const pendingImage = this.pendingImageFile;
          if (!pendingImage) {
            this.saving.set(false);
            this.snackBar.open('Product created', 'Close', { duration: 3000 });
            void this.router.navigate([this.manageBasePath(), p.id, 'edit']);
            return;
          }

          this.uploading.set(true);
          this.productService.uploadImage(p.id, pendingImage, true).subscribe({
            next: () => {
              this.saving.set(false);
              this.uploading.set(false);
              this.pendingImageFile = null;
              this.selectedImageName.set(null);
              this.selectedImagePreviewUrl.set(null);
              this.snackBar.open('Product created and image uploaded', 'Close', { duration: 3000 });
              void this.router.navigate([this.manageBasePath(), p.id, 'edit']);
            },
            error: () => {
              this.saving.set(false);
              this.uploading.set(false);
              this.snackBar.open('Product created, but image upload failed', 'Close', { duration: 4000 });
              void this.router.navigate([this.manageBasePath(), p.id, 'edit']);
            }
          });
        },
        error: () => this.saving.set(false)
      });
    }
  }

  onImageSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;

    this.pendingImageFile = file;
    this.selectedImageName.set(file.name);

    const existingPreview = this.selectedImagePreviewUrl();
    if (existingPreview) {
      URL.revokeObjectURL(existingPreview);
    }
    this.selectedImagePreviewUrl.set(URL.createObjectURL(file));

    const id = this.product()?.id;
    if (!id) {
      return;
    }

    this.uploading.set(true);
    this.productService.uploadImage(id, file, this.product()!.images.length === 0).subscribe({
      next: () => {
        this.productService.getForManagement(id).subscribe({
          next: (p) => {
            this.product.set(p);
            this.pendingImageFile = null;
            this.selectedImageName.set(null);
            const preview = this.selectedImagePreviewUrl();
            if (preview) URL.revokeObjectURL(preview);
            this.selectedImagePreviewUrl.set(null);
            this.uploading.set(false);
            this.snackBar.open('Image uploaded', 'Close', { duration: 3000 });
          },
          error: () => this.uploading.set(false)
        });
      },
      error: () => this.uploading.set(false)
    });
  }

  deleteImage(imageId: string): void {
    this.productService.deleteImage(imageId).subscribe({
      next: () => {
        const id = this.product()?.id;
        if (!id) return;
        this.productService.getForManagement(id).subscribe((p) => this.product.set(p));
        this.snackBar.open('Image removed', 'Close', { duration: 3000 });
      }
    });
  }

  imageUrl(url: string): string | null {
    return resolveAssetUrl(url);
  }

  manageBasePath(): string {
    return this.router.url.startsWith('/admin') ? '/admin/products' : '/vendor/products';
  }

  removeSelectedImage(): void {
    const preview = this.selectedImagePreviewUrl();
    if (preview) URL.revokeObjectURL(preview);
    this.pendingImageFile = null;
    this.selectedImageName.set(null);
    this.selectedImagePreviewUrl.set(null);
  }

  hasSelectedImage(): boolean {
    return !!this.pendingImageFile;
  }

  private createSpecGroup(name = '', value = '', order = 0) {
    return this.fb.nonNullable.group({
      name: [name, Validators.required],
      value: [value, Validators.required],
      displayOrder: [order]
    });
  }

  private patchForm(p: ProductDetail): void {
    this.form.patchValue({
      categoryId: p.categoryId,
      name: p.name,
      shortDescription: p.shortDescription ?? '',
      description: p.description ?? '',
      sku: p.sku,
      price: p.price,
      compareAtPrice: p.compareAtPrice ?? null,
      stockQuantity: p.stockQuantity,
      lowStockThreshold: p.lowStockThreshold,
      isActive: p.isActive,
      isFeatured: p.isFeatured
    });
    this.specifications.clear();
    for (const spec of p.specifications) {
      this.specifications.push(this.createSpecGroup(spec.name, spec.value, spec.displayOrder));
    }
  }

  ngOnDestroy(): void {
    const preview = this.selectedImagePreviewUrl();
    if (preview) URL.revokeObjectURL(preview);
  }
}
