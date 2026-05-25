import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatTableModule } from '@angular/material/table';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ProductDetail } from '../../../core/models/product.model';
import { Review } from '../../../core/models/review.model';
import { resolveAssetUrl } from '../../../core/utils/asset-url';
import { AuthService } from '../../../services/auth.service';
import { FavoriteService } from '../../../services/favorite.service';
import { ProductService } from '../../../services/product.service';
import { ReviewService } from '../../../services/review.service';
import { CartStateService } from '../../../services/cart-state.service';
import { WishlistService } from '../../../services/wishlist.service';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';
import { StarRatingComponent } from '../../../shared/components/star-rating/star-rating.component';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    DecimalPipe,
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatTableModule,
    LoadingSpinnerComponent,
    StarRatingComponent
  ],
  templateUrl: './product-detail.component.html',
  styleUrl: './product-detail.component.scss'
})
export class ProductDetailComponent {
  readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly productService = inject(ProductService);
  private readonly cartState = inject(CartStateService);
  private readonly wishlistService = inject(WishlistService);
  private readonly favoriteService = inject(FavoriteService);
  private readonly reviewService = inject(ReviewService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly loading = signal(true);
  readonly product = signal<ProductDetail | null>(null);
  readonly selectedImage = signal<string | null>(null);
  readonly inWishlist = signal(false);
  readonly inFavorites = signal(false);
  readonly reviews = signal<Review[]>([]);
  readonly reviewRating = signal(5);

  readonly reviewForm = this.fb.nonNullable.group({
    title: [''],
    comment: ['', [Validators.required, Validators.maxLength(2000)]]
  });

  constructor() {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.loading.set(false);
      return;
    }

    this.productService.getById(id).subscribe({
      next: (p) => {
        this.product.set(p);
        const imgs = p.images ?? [];
        this.selectedImage.set(resolveAssetUrl(p.primaryImageUrl ?? imgs[0]?.imageUrl));
        this.loading.set(false);
        this.loadReviews(id);
        if (this.auth.isAuthenticated()) {
          this.loadSavedState(id);
        }
      },
      error: () => this.loading.set(false)
    });
  }

  imageUrl(url?: string | null): string | null {
    return resolveAssetUrl(url);
  }

  addToCart(): void {
    const p = this.product();
    if (!p || p.stockQuantity < 1) {
      return;
    }
    this.cartState.addToCart(p.id, 1, {
      name: p.name,
      price: p.price,
      imageUrl: p.primaryImageUrl ?? p.images?.[0]?.imageUrl
    });
    this.snackBar.open('Added to cart', 'View cart', { duration: 3000 }).onAction().subscribe(() => {
      void this.router.navigate(['/cart']);
    });
  }

  toggleWishlist(): void {
    const p = this.product();
    if (!p || !this.auth.isAuthenticated()) return;
    const removing = this.inWishlist();
    const action = removing ? this.wishlistService.remove(p.id) : this.wishlistService.add(p.id);
    action.subscribe({
      next: () => {
        this.inWishlist.update((v) => !v);
        this.snackBar.open(removing ? 'Removed from wishlist' : 'Added to wishlist', 'Close', { duration: 2500 });
      }
    });
  }

  toggleFavorite(): void {
    const p = this.product();
    if (!p || !this.auth.isAuthenticated()) return;
    const removing = this.inFavorites();
    const action = removing ? this.favoriteService.remove(p.id) : this.favoriteService.add(p.id);
    action.subscribe({
      next: () => {
        this.inFavorites.update((v) => !v);
        this.snackBar.open(removing ? 'Removed from favorites' : 'Added to favorites', 'Close', { duration: 2500 });
      }
    });
  }

  submitReview(): void {
    const p = this.product();
    if (!p || this.reviewForm.invalid || !this.auth.isAuthenticated()) return;

    this.reviewService
      .create({
        productId: p.id,
        rating: this.reviewRating(),
        title: this.reviewForm.value.title || undefined,
        comment: this.reviewForm.getRawValue().comment
      })
      .subscribe({
        next: () => {
          this.snackBar.open('Review submitted', 'Close', { duration: 3000 });
          this.reviewForm.reset({ title: '', comment: '' });
          this.reviewRating.set(5);
          this.loadReviews(p.id);
        }
      });
  }

  private loadReviews(productId: string): void {
    this.reviewService.getByProduct(productId).subscribe({
      next: (items) => this.reviews.set(items)
    });
  }

  private loadSavedState(productId: string): void {
    this.wishlistService.exists(productId).subscribe({
      next: (r) => this.inWishlist.set(r.exists)
    });
    this.favoriteService.exists(productId).subscribe({
      next: (r) => this.inFavorites.set(r.exists)
    });
  }
}
