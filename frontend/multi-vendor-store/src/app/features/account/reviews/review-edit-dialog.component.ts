import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Review, UpdateReviewRequest } from '../../../core/models/review.model';
import { StarRatingComponent } from '../../../shared/components/star-rating/star-rating.component';

@Component({
  selector: 'app-review-edit-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    StarRatingComponent
  ],
  template: `
    <h2 mat-dialog-title>Edit review</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="flex flex-col gap-4 min-w-[300px] pt-2">
        <div>
          <p class="text-sm text-slate-600 mb-2">Rating</p>
          <app-star-rating [value]="form.controls.rating.value" (valueChange)="form.controls.rating.setValue($event)" />
        </div>
        <mat-form-field appearance="outline">
          <mat-label>Title</mat-label>
          <input matInput formControlName="title" />
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>Comment</mat-label>
          <textarea matInput rows="4" formControlName="comment"></textarea>
        </mat-form-field>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancel</button>
      <button mat-flat-button color="primary" [disabled]="form.invalid" (click)="save()">Save</button>
    </mat-dialog-actions>
  `
})
export class ReviewEditDialogComponent {
  readonly data = inject<{ review: Review }>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<ReviewEditDialogComponent, UpdateReviewRequest>);
  private readonly fb = inject(FormBuilder);

  readonly form = this.fb.nonNullable.group({
    rating: [this.data.review.rating, [Validators.required, Validators.min(1), Validators.max(5)]],
    title: [this.data.review.title ?? ''],
    comment: [this.data.review.comment, Validators.required]
  });

  save(): void {
    if (this.form.valid) this.dialogRef.close(this.form.getRawValue());
  }
}
