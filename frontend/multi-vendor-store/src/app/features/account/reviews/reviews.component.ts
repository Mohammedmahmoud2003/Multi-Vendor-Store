import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { RouterLink } from '@angular/router';
import { Review } from '../../../core/models/review.model';
import { ReviewService } from '../../../services/review.service';
import { EmptyStateComponent } from '../../../shared/components/empty-state/empty-state.component';
import { LoadingSpinnerComponent } from '../../../shared/components/loading-spinner/loading-spinner.component';
import { StarRatingComponent } from '../../../shared/components/star-rating/star-rating.component';
import { ReviewEditDialogComponent } from './review-edit-dialog.component';

@Component({
  selector: 'app-reviews',
  standalone: true,
  imports: [
    DatePipe,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    EmptyStateComponent,
    LoadingSpinnerComponent,
    StarRatingComponent
  ],
  templateUrl: './reviews.component.html',
  styleUrl: './reviews.component.scss'
})
export class ReviewsComponent implements OnInit {
  private readonly reviewService = inject(ReviewService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);

  readonly loading = signal(true);
  readonly reviews = signal<Review[]>([]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.reviewService.getMyReviews().subscribe({
      next: (items) => {
        this.reviews.set(items);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  edit(review: Review): void {
    const ref = this.dialog.open(ReviewEditDialogComponent, {
      width: '480px',
      maxWidth: '95vw',
      data: { review }
    });
    ref.afterClosed().subscribe((result) => {
      if (!result) return;
      this.reviewService.update(review.id, result).subscribe(() => {
        this.snackBar.open('Review updated', 'Close', { duration: 3000 });
        this.load();
      });
    });
  }

  delete(id: string): void {
    if (!confirm('Delete this review?')) return;
    this.reviewService.delete(id).subscribe(() => {
      this.snackBar.open('Review deleted', 'Close', { duration: 3000 });
      this.load();
    });
  }
}
