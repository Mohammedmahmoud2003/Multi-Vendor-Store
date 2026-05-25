import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, map, of, switchMap, tap, throwError } from 'rxjs';
import { StorageKeys } from '../core/constants/storage-keys';
import {
  AuthResponse,
  AuthUser,
  ConfirmEmailRequest,
  ForgotPasswordRequest,
  LoginRequest,
  MessageResponse,
  RefreshTokenRequest,
  RegisterRequest,
  ResetPasswordRequest
} from '../core/models/auth.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);

  private refreshInFlight: Observable<AuthResponse> | null = null;

  readonly currentUser = signal<AuthUser | null>(this.loadUser());
  readonly isAuthenticated = signal(this.hasValidSession());

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.api.post<AuthResponse>('auth/login', request).pipe(
      tap((response) => this.handleAuthResponse(response))
    );
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.api.post<AuthResponse>('auth/register', request).pipe(
      tap((response) => {
        if (!response.requiresEmailConfirmation) {
          this.handleAuthResponse(response);
        }
      })
    );
  }

  refreshToken(): Observable<AuthResponse> {
    const accessToken = this.getAccessToken();
    const refreshToken = this.getRefreshToken();

    if (!accessToken || !refreshToken) {
      return throwError(() => new Error('No refresh token available'));
    }

    if (this.refreshInFlight) {
      return this.refreshInFlight;
    }

    const payload: RefreshTokenRequest = { accessToken, refreshToken };
    this.refreshInFlight = this.api.post<AuthResponse>('auth/refresh-token', payload).pipe(
      tap((response) => this.handleAuthResponse(response)),
      catchError((err) => {
        this.clearSession();
        return throwError(() => err);
      }),
      tap(() => {
        this.refreshInFlight = null;
      })
    );

    return this.refreshInFlight;
  }

  logout(callApi = true): Observable<void> {
    const refreshToken = this.getRefreshToken();
    this.clearSession();

    if (!callApi || !refreshToken) {
      void this.router.navigate(['/auth/login']);
      return of(void 0);
    }

    return this.api
      .post<MessageResponse>('auth/revoke-token', { refreshToken })
      .pipe(
        map(() => void 0),
        catchError(() => of(void 0)),
        tap(() => void this.router.navigate(['/auth/login']))
      );
  }

  forgotPassword(request: ForgotPasswordRequest): Observable<MessageResponse> {
    return this.api.post<MessageResponse>('auth/forgot-password', request);
  }

  resetPassword(request: ResetPasswordRequest): Observable<MessageResponse> {
    return this.api.post<MessageResponse>('auth/reset-password', request);
  }

  confirmEmail(request: ConfirmEmailRequest): Observable<MessageResponse> {
    return this.api.post<MessageResponse>('auth/confirm-email', request);
  }

  resendConfirmation(email: string): Observable<MessageResponse> {
    return this.api.post<MessageResponse>('auth/resend-confirmation', { email });
  }

  getAccessToken(): string | null {
    return localStorage.getItem(StorageKeys.AccessToken);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(StorageKeys.RefreshToken);
  }

  hasRole(...roles: string[]): boolean {
    const userRoles = this.currentUser()?.roles ?? [];
    return roles.some((r) => userRoles.includes(r) || (r === 'Vendor' && userRoles.includes('Seller')));
  }

  isAccessTokenExpired(): boolean {
    const expires = localStorage.getItem(StorageKeys.AccessTokenExpiresAt);
    if (!expires) return true;
    return new Date(expires).getTime() <= Date.now() + 30_000;
  }

  private hasValidSession(): boolean {
    return !!this.getAccessToken() && !!this.getRefreshToken() && !!this.loadUser();
  }

  private handleAuthResponse(response: AuthResponse): void {
    const accessToken = response.accessToken ?? response.token ?? '';
    const user: AuthUser = {
      userId: response.userId,
      email: response.email,
      firstName: response.firstName,
      lastName: response.lastName,
      roles: response.roles,
      emailConfirmed: response.emailConfirmed
    };

    localStorage.setItem(StorageKeys.AccessToken, accessToken);
    localStorage.setItem(StorageKeys.RefreshToken, response.refreshToken);
    localStorage.setItem(
      StorageKeys.AccessTokenExpiresAt,
      response.accessTokenExpiresAt ?? response.expiresAt ?? ''
    );
    localStorage.setItem(StorageKeys.AuthUser, JSON.stringify(user));

    this.currentUser.set(user);
    this.isAuthenticated.set(true);
  }

  private clearSession(): void {
    localStorage.removeItem(StorageKeys.AccessToken);
    localStorage.removeItem(StorageKeys.RefreshToken);
    localStorage.removeItem(StorageKeys.AccessTokenExpiresAt);
    localStorage.removeItem(StorageKeys.AuthUser);
    this.currentUser.set(null);
    this.isAuthenticated.set(false);
  }

  private loadUser(): AuthUser | null {
    const raw = localStorage.getItem(StorageKeys.AuthUser);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as AuthUser;
    } catch {
      return null;
    }
  }
}
