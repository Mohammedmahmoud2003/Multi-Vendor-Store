import { Component, inject, OnInit, signal } from '@angular/core';
import { WishlistItem } from '../../../core/models/product-summary.model';
import { WishlistService } from '../../../services/wishlist.service';
import { EmptyStateComponent } from '../../../shared/components/empty-state/empty-state.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';
import { SavedProductCardComponent } from '../../../shared/components/saved-product-card/saved-product-card.component';

@Component({
  selector: 'app-wishlist',
  standalone: true,
  imports: [EmptyStateComponent, LoadingSpinnerComponent, SavedProductCardComponent],
  template: `
    <h2 class="text-xl font-semibold text-slate-900 mb-6">Wishlist</h2>
    @if (loading()) {
      <app-loading-spinner />
    } @else if (items().length === 0) {
      <app-empty-state
        icon="favorite_border"
        title="Your wishlist is empty"
        message="Save products you want to buy later."
      />
    } @else {
      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
        @for (item of items(); track item.id) {
          <app-saved-product-card [product]="item.product" (remove)="remove($event)" />
        }
      </div>
    }
  `
})
export class WishlistComponent implements OnInit {
  private readonly wishlistService = inject(WishlistService);
  readonly loading = signal(true);
  readonly items = signal<WishlistItem[]>([]);

  ngOnInit(): void {
    this.wishlistService.getAll().subscribe({
      next: (items) => {
        this.items.set(items);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  remove(productId: string): void {
    this.wishlistService.remove(productId).subscribe(() => {
      this.items.update((list) => list.filter((i) => i.productId !== productId));
    });
  }
}
