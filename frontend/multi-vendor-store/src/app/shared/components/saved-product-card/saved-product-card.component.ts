import { CurrencyPipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { ProductSummary } from '../../../core/models/product-summary.model';
import { resolveAssetUrl } from '../../../core/utils/asset-url';

@Component({
  selector: 'app-saved-product-card',
  standalone: true,
  imports: [MatCardModule, MatButtonModule, MatIconModule, RouterLink, CurrencyPipe],
  template: `
    <mat-card class="h-full flex flex-col overflow-hidden hover:shadow-md transition-shadow">
      <a [routerLink]="['/products', product().id]" class="block aspect-square bg-slate-100 overflow-hidden">
        @if (imageUrl) {
          <img [src]="imageUrl" [alt]="product().name" class="w-full h-full object-cover" />
        } @else {
          <div class="w-full h-full flex items-center justify-center text-slate-400">
            <mat-icon class="!text-5xl">image</mat-icon>
          </div>
        }
      </a>
      <mat-card-content class="!p-4 flex-1 flex flex-col">
        <a [routerLink]="['/products', product().id]" class="font-semibold text-slate-800 hover:text-brand-600 line-clamp-2">
          {{ product().name }}
        </a>
        <p class="text-sm text-slate-500 mt-1">{{ product().sellerName }}</p>
        <p class="text-lg font-bold text-brand-700 mt-2">{{ product().price | currency }}</p>
      </mat-card-content>
      <mat-card-actions class="!px-4 !pb-4">
        <button mat-stroked-button color="warn" class="w-full" (click)="remove.emit(product().id)">
          <mat-icon>delete</mat-icon>
          Remove
        </button>
      </mat-card-actions>
    </mat-card>
  `
})
export class SavedProductCardComponent {
  readonly product = input.required<ProductSummary>();
  readonly remove = output<string>();

  get imageUrl(): string | null {
    return resolveAssetUrl(this.product().primaryImageUrl);
  }
}
