import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { AuthState } from '../models/auth.models';
import { StringHelper } from '../../../shared/utils/string.helper';

@Injectable({providedIn: 'root'})
export class AuthStateService {
  private readonly _authState$ = new BehaviorSubject<AuthState | undefined>(undefined);
  public readonly authState$ = this._authState$.asObservable();

  setAuthState(authState: AuthState): void {
    this._authState$.next(authState);
    if (!StringHelper.StringIsNullOrWhiteSpace(authState?.accessToken)) {
      localStorage.setItem('accessToken', authState.accessToken ?? '');
    }

  }

  getAuthState(): AuthState | undefined {
    return this._authState$.value;
  }

  logout(): void {
    this._authState$.next(undefined);
    localStorage.removeItem('accessToken');
  }
}
