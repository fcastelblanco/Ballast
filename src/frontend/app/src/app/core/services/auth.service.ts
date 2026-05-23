import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { AuthTokenDto, LoginRequest, RegisterRequest } from '../models/auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly _token = signal<string | null>(localStorage.getItem('token'));

  readonly token = this._token.asReadonly();
  readonly isAuthenticated = computed(() => !!this._token());

  login(req: LoginRequest) {
    return this.http.post<AuthTokenDto>('/auth/login', req).pipe(
      tap(res => this.persist(res.token))
    );
  }

  register(req: RegisterRequest) {
    return this.http.post<AuthTokenDto>('/auth/register', req).pipe(
      tap(res => this.persist(res.token))
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    this._token.set(null);
    this.router.navigate(['/login']);
  }

  private persist(token: string): void {
    localStorage.setItem('token', token);
    this._token.set(token);
  }
}
