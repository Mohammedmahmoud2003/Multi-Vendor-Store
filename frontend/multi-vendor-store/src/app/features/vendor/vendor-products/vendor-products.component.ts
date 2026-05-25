import { CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { PaginatedResult } from '../../../core/models/api-response.model';
import { ProductFilter } from '../../../core/models/product-filter.model';
import { Product } from '../../../core/models/product.model';
import { AuthService } from '../../../services/auth.service';
import { ProductService } from '../../../services/product.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-vendor-products',
  standalone: true,
  imports: [
    RouterLink,
    CurrencyPipe,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    MatChipsModule,
    MatPaginatorModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './vendor-products.component.html',
  styleUrl: './vendor-products.component.scss'
})
export class VendorProductsComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  readonly auth = inject(AuthService);

  readonly loading = signal(true);
  readonly products = signal<Product[]>([]);
  readonly pagination = signal<PaginatedResult<Product> | null>(null);

  readonly displayedColumns = ['name', 'sku', 'price', 'stock', 'status', 'actions'];
  filter: ProductFilter = { pageNumber: 1, pageSize: 10, sortBy: 'createdAt', sortDescending: true };

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    const req$ = this.isAdminPanel()
      ? this.productService.getAllForAdmin(this.filter)
      : this.productService.getMyProducts(this.filter);

    req$.subscribe({
      next: (result) => {
        this.products.set(result.items);
        this.pagination.set(result);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  onPage(event: PageEvent): void {
    this.filter = { ...this.filter, pageNumber: event.pageIndex + 1, pageSize: event.pageSize };
    this.load();
  }

  deleteProduct(id: string): void {
    if (!confirm('Delete this product?')) return;
    this.productService.delete(id).subscribe({
      next: () => {
        this.snackBar.open('Product deleted', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }

  manageBasePath(): string {
    return this.isAdminPanel() ? '/admin/products' : '/vendor/products';
  }

  private isAdminPanel(): boolean {
    return this.router.url.startsWith('/admin');
  }
}
