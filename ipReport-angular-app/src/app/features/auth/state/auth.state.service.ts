import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { AuthState } from '../models/auth.models';

@Injectable({providedIn: 'root'})
export class AuthStateService {
  private readonly _authState$ = new BehaviorSubject<AuthState | undefined>({
    user: null,
    accessToken: null,
    accessTokenExpiresAtUtc: null
  });
  public readonly authState$ = this._authState$.asObservable();

  setAuthState(authState: AuthState): void {
    this._authState$.next(authState);
  }

  getAuthState(): AuthState | undefined {
    return this._authState$.value;
  }

  logout(): void {
    this._authState$.next(undefined);
  }
}
