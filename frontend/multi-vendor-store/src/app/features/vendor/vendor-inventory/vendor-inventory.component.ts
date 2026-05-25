import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatTableModule } from '@angular/material/table';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Product } from '../../../core/models/product.model';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';
import { ProductService } from '../../../services/product.service';

@Component({
  selector: 'app-vendor-inventory',
  standalone: true,
  imports: [
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    MatFormFieldModule,
    MatInputModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './vendor-inventory.component.html',
  styleUrl: './vendor-inventory.component.scss'
})
export class VendorInventoryComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly fb = inject(FormBuilder);
  private readonly snackBar = inject(MatSnackBar);

  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly products = signal<Product[]>([]);
  readonly selected = signal<Product | null>(null);
  readonly displayedColumns = ['name', 'sku', 'stock', 'threshold', 'status', 'actions'];

  readonly filterForm = this.fb.nonNullable.group({
    searchTerm: ['']
  });

  readonly stockForm = this.fb.nonNullable.group({
    stockQuantity: [0, [Validators.required, Validators.min(0)]],
    lowStockThreshold: [5, [Validators.required, Validators.min(0)]]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.productService
      .getMyProducts({
        pageNumber: 1,
        pageSize: 200,
        searchTerm: this.filterForm.controls.searchTerm.value || undefined,
        sortBy: 'createdAt',
        sortDescending: true
      })
      .subscribe({
        next: (result) => {
          this.products.set(result.items);
          if (!this.selected() && result.items.length > 0) {
            this.select(result.items[0]);
          }
          this.loading.set(false);
        },
        error: () => this.loading.set(false)
      });
  }

  select(product: Product): void {
    this.selected.set(product);
    this.stockForm.patchValue({
      stockQuantity: product.stockQuantity,
      lowStockThreshold: product.lowStockThreshold
    });
  }

  save(): void {
    const product = this.selected();
    if (!product || this.stockForm.invalid) return;

    this.saving.set(true);
    this.productService.updateInventory(product.id, this.stockForm.getRawValue()).subscribe({
      next: (updated) => {
        this.saving.set(false);
        this.selected.set(updated);
        this.snackBar.open('Inventory updated', 'Close', { duration: 3000 });
        this.load();
      },
      error: () => this.saving.set(false)
    });
  }

  stockState(product: Product): string {
    const threshold = product.lowStockThreshold;
    if (product.stockQuantity <= 0) return 'Out of stock';
    if (product.stockQuantity <= threshold) return 'Low stock';
    return 'Healthy';
  }

  stockClass(product: Product): string {
    const state = this.stockState(product);
    if (state === 'Out of stock') return 'text-rose-700 bg-rose-100';
    if (state === 'Low stock') return 'text-amber-700 bg-amber-100';
    return 'text-emerald-700 bg-emerald-100';
  }
}
