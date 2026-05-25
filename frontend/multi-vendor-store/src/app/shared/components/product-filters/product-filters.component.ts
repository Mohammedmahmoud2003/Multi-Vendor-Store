import { Component, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { CategoryTree } from '../../../core/models/category.model';
import { ProductFilter } from '../../../core/models/product-filter.model';

@Component({
  selector: 'app-product-filters',
  standalone: true,
  imports: [
    FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCheckboxModule,
    MatIconModule
  ],
  templateUrl: './product-filters.component.html',
  styleUrl: './product-filters.component.scss'
})
export class ProductFiltersComponent {
  private applyTimer?: ReturnType<typeof setTimeout>;

  readonly categories = input<CategoryTree[]>([]);
  readonly filter = input.required<ProductFilter>();
  readonly filterChange = output<ProductFilter>();
  readonly apply = output<void>();
  readonly reset = output<void>();

  readonly sortOptions = [
    { value: 'createdAt', label: 'Newest' },
    { value: 'name', label: 'Name' },
    { value: 'price', label: 'Price' },
    { value: 'rating', label: 'Rating' }
  ];

  readonly ratingOptions = [
    { value: 0, label: 'Any rating' },
    { value: 3, label: '3+ stars' },
    { value: 4, label: '4+ stars' }
  ];

  flatCategories(): { id: string; label: string }[] {
    const result: { id: string; label: string }[] = [{ id: '', label: 'All categories' }];
    const walk = (nodes: CategoryTree[], prefix = '') => {
      for (const node of nodes) {
        result.push({ id: node.id, label: `${prefix}${node.name}` });
        if (node.subCategories?.length) walk(node.subCategories, `${prefix}  `);
      }
    };
    walk(this.categories());
    return result;
  }

  patch(partial: Partial<ProductFilter>): void {
    const nextFilter = { ...this.filter(), ...partial };
    this.filterChange.emit(nextFilter);

    if (this.applyTimer) {
      clearTimeout(this.applyTimer);
    }

    this.applyTimer = setTimeout(() => {
      this.apply.emit();
    }, 250);
  }
}
