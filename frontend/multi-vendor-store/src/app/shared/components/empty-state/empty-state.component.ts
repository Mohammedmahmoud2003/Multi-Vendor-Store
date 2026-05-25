import { Component, input } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-empty-state',
  standalone: true,
  imports: [MatIconModule, MatButtonModule],
  template: `
    <div class="flex flex-col items-center justify-center py-16 px-4 text-center">
      <mat-icon class="!text-6xl !w-16 !h-16 text-slate-300 mb-4">{{ icon() }}</mat-icon>
      <h3 class="text-lg font-semibold text-slate-800 mb-2">{{ title() }}</h3>
      <p class="text-slate-500 max-w-md mb-6">{{ message() }}</p>
      <ng-content />
    </div>
  `
})
export class EmptyStateComponent {
  readonly icon = input('inbox');
  readonly title = input('Nothing here yet');
  readonly message = input('Check back later.');
}
