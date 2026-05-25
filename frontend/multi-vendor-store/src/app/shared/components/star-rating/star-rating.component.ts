import { Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-star-rating',
  standalone: true,
  imports: [MatIconModule, MatButtonModule],
  template: `
    <div class="inline-flex items-center gap-0.5">
      @for (star of stars; track star) {
        <button
          type="button"
          mat-icon-button
          class="!w-8 !h-8"
          [disabled]="readonly()"
          (click)="select(star)"
        >
          <mat-icon class="!text-xl" [class.text-amber-400]="star <= value()" [class.text-slate-300]="star > value()">
            {{ star <= value() ? 'star' : 'star_border' }}
          </mat-icon>
        </button>
      }
    </div>
  `
})
export class StarRatingComponent {
  readonly value = input(0);
  readonly readonly = input(false);
  readonly valueChange = output<number>();

  readonly stars = [1, 2, 3, 4, 5];

  select(star: number): void {
    if (!this.readonly()) {
      this.valueChange.emit(star);
    }
  }
}
