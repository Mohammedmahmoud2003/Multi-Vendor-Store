import { Component, inject, OnInit, signal } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { CategoryTree } from '../../../core/models/category.model';
import { PaginatedResult } from '../../../core/models/api-response.model';
import { ProductFilter } from '../../../core/models/product-filter.model';
import { Product } from '../../../core/models/product.model';
import { CategoryService } from '../../../services/category.service';
import { ProductService } from '../../../services/product.service';
import { ProductCardComponent } from '../../../shared/components/product-card/product-card.component';
import { ProductFiltersComponent } from '../../../shared/components/product-filters/product-filters.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [
    MatIconModule,
    MatPaginatorModule,
    ProductCardComponent,
    ProductFiltersComponent,
    LoadingSpinnerComponent
  ],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss'
})
export class ProductListComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);

  readonly loading = signal(false);
  readonly products = signal<Product[]>([]);
  readonly categories = signal<CategoryTree[]>([]);
  readonly pagination = signal<PaginatedResult<Product> | null>(null);

  filter: ProductFilter = {
    pageNumber: 1,
    pageSize: 12,
    sortBy: 'createdAt',
    sortDescending: true
  };

  ngOnInit(): void {
    this.categoryService.getTree().subscribe({
      next: (tree) => this.categories.set(tree)
    });
    this.loadProducts();
  }

  onFilterChange(filter: ProductFilter): void {
    this.filter = {
      ...filter,
      pageNumber: 1
    };
  }

  loadProducts(): void {
    this.loading.set(true);
    this.productService.search(this.filter).subscribe({
      next: (result) => {
        this.products.set(result.items);
        this.pagination.set(result);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  onPage(event: PageEvent): void {
    this.filter = {
      ...this.filter,
      pageNumber: event.pageIndex + 1,
      pageSize: event.pageSize
    };
    this.loadProducts();
  }

  applyFilters(): void {
    this.loadProducts();
  }

  resetFilters(): void {
    this.filter = {
      pageNumber: 1,
      pageSize: 12,
      sortBy: 'createdAt',
      sortDescending: true
    };
    this.loadProducts();
  }
}
