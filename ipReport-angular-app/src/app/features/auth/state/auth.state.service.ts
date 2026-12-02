import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { AuthState } from '../models/auth.models';

@Injectable({providedIn: 'root'})
export class AuthStateService {
  private readonly _authStateSubject = new BehaviorSubject<AuthState | undefined>({
    user: null,
    accessToken: null,
    accessTokenExpiresAtUtc: null
  });
  public readonly authStateSubject = this._authStateSubject.asObservable();

  setAuthState(authState: AuthState): void {
    this._authStateSubject.next(authState);
  }

  getAuthState(): AuthState | undefined {
    return this._authStateSubject.value;
  }

  logout(): void {
    this._authStateSubject.next(undefined);
  }
}
