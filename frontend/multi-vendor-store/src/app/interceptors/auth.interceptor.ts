import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

const AUTH_PATHS = ['/auth/login', '/auth/register', '/auth/refresh-token', '/auth/forgot-password', '/auth/reset-password'];

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const isAuthEndpoint = AUTH_PATHS.some((p) => req.url.includes(p));

  const token = auth.getAccessToken();
  const authReq = token && !isAuthEndpoint
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status !== 401 || isAuthEndpoint || req.url.includes('refresh-token')) {
        return throwError(() => error);
      }

      return auth.refreshToken().pipe(
        switchMap((session) => {
          const retry = req.clone({
            setHeaders: { Authorization: `Bearer ${session.accessToken ?? session.token}` }
          });
          return next(retry);
        }),
        catchError((refreshErr) => {
          auth.logout(false);
          return throwError(() => refreshErr);
        })
      );
    })
  );
};
