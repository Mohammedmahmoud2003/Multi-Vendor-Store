import { DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { OrderTrackingStep } from '../../../core/models/order.model';

@Component({
  selector: 'app-order-status-stepper',
  standalone: true,
  imports: [DatePipe, MatIconModule],
  template: `
    <ol class="relative border-l-2 border-slate-200 ml-3 space-y-6">
      @for (step of steps(); track step.status) {
        <li class="ml-6">
          <span
            class="absolute -left-[11px] flex items-center justify-center w-5 h-5 rounded-full ring-4 ring-white"
            [class]="
              step.isCurrent
                ? 'bg-brand-600'
                : step.isCompleted
                  ? 'bg-green-500'
                  : 'bg-slate-300'
            "
          >
            @if (step.isCompleted && !step.isCurrent) {
              <mat-icon class="!text-[14px] !w-[14px] !h-[14px] text-white">check</mat-icon>
            }
          </span>
          <h3
            class="font-semibold"
            [class]="step.isCurrent ? 'text-brand-700' : step.isCompleted ? 'text-slate-900' : 'text-slate-400'"
          >
            {{ step.label }}
          </h3>
          @if (step.completedAt) {
            <p class="text-xs text-slate-500 mt-0.5">{{ step.completedAt | date: 'medium' }}</p>
          }
        </li>
      }
    </ol>
  `
})
export class OrderStatusStepperComponent {
  readonly steps = input.required<OrderTrackingStep[]>();
}
