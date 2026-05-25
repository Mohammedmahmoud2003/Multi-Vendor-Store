import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';
import { ApiResponse } from '../core/models/api-response.model';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const snackBar = inject(MatSnackBar);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const apiError = error.error as ApiResponse<unknown> | undefined;
      const validationProblem = extractValidationProblem(error.error);
      const message =
        validationProblem ||
        apiError?.errors?.join(', ') ||
        (apiError?.message && apiError.message !== 'One or more validation failures occurred.'
          ? apiError.message
          : '') ||
        error.message ||
        'An unexpected error occurred';

      snackBar.open(message, 'Close', { duration: 5000 });
      return throwError(() => error);
    })
  );
};

function extractValidationProblem(payload: unknown): string | null {
  if (!payload || typeof payload !== 'object') return null;

  const maybeValidation = payload as {
    errors?: unknown;
    title?: unknown;
    message?: unknown;
  };

  if (Array.isArray(maybeValidation.errors)) {
    const messages = maybeValidation.errors.filter((item): item is string => typeof item === 'string' && item.trim().length > 0);
    if (messages.length > 0) {
      return messages.join(', ');
    }
  }

  if (maybeValidation.errors && typeof maybeValidation.errors === 'object') {
    const messages = Object.values(maybeValidation.errors as Record<string, unknown>)
      .flatMap((value) => (Array.isArray(value) ? value : [value]))
      .filter((item): item is string => typeof item === 'string' && item.trim().length > 0);

    if (messages.length > 0) {
      return messages.join(', ');
    }
  }

  if (typeof maybeValidation.message === 'string' && maybeValidation.message.trim().length > 0) {
    return maybeValidation.message;
  }

  if (typeof maybeValidation.title === 'string' && maybeValidation.title.trim().length > 0) {
    return maybeValidation.title;
  }

  return null;
}
