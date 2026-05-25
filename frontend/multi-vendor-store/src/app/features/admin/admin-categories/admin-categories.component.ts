import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Category, CategoryTree, CreateCategoryRequest } from '../../../core/models/category.model';
import { CategoryService } from '../../../services/category.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-admin-categories',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCheckboxModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './admin-categories.component.html',
  styleUrl: './admin-categories.component.scss'
})
export class AdminCategoriesComponent implements OnInit {
  private readonly categoryService = inject(CategoryService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly loading = signal(true);
  readonly tree = signal<CategoryTree[]>([]);
  readonly flat = signal<Category[]>([]);
  editingId: string | null = null;

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    description: [''],
    parentCategoryId: [''],
    displayOrder: [0],
    isActive: [true]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.categoryService.getTree(false).subscribe({
      next: (tree) => {
        this.tree.set(tree);
        this.categoryService.getAll().subscribe({
          next: (all) => {
            this.flat.set(all);
            this.loading.set(false);
          },
          error: () => this.loading.set(false)
        });
      },
      error: () => this.loading.set(false)
    });
  }

  parentOptions(): { id: string; label: string }[] {
    return [{ id: '', label: '(Top level)' }, ...this.flat().map((c) => ({ id: c.id, label: c.name }))];
  }

  startEdit(cat: Category): void {
    this.editingId = cat.id;
    this.form.patchValue({
      name: cat.name,
      description: cat.description ?? '',
      parentCategoryId: cat.parentCategoryId ?? '',
      displayOrder: cat.displayOrder ?? 0,
      isActive: cat.isActive
    });
  }

  cancelEdit(): void {
    this.editingId = null;
    this.form.reset({ name: '', description: '', parentCategoryId: '', displayOrder: 0, isActive: true });
  }

  save(): void {
    if (this.form.invalid) return;
    const raw = this.form.getRawValue();
    const payload: CreateCategoryRequest = {
      name: raw.name,
      description: raw.description || undefined,
      parentCategoryId: raw.parentCategoryId || undefined,
      displayOrder: raw.displayOrder,
      isActive: raw.isActive
    };

    const req$ = this.editingId
      ? this.categoryService.update(this.editingId, payload)
      : this.categoryService.create(payload);

    req$.subscribe({
      next: () => {
        this.snackBar.open(this.editingId ? 'Category updated' : 'Category created', 'Close', { duration: 3000 });
        this.cancelEdit();
        this.load();
      }
    });
  }

  delete(id: string): void {
    if (!confirm('Delete this category?')) return;
    this.categoryService.delete(id).subscribe({
      next: () => {
        this.snackBar.open('Category deleted', 'Close', { duration: 3000 });
        this.load();
      }
    });
  }

  renderTree(nodes: CategoryTree[], depth = 0): { node: CategoryTree; depth: number }[] {
    const result: { node: CategoryTree; depth: number }[] = [];
    for (const node of nodes) {
      result.push({ node, depth });
      if (node.subCategories?.length) {
        result.push(...this.renderTree(node.subCategories, depth + 1));
      }
    }
    return result;
  }
}
