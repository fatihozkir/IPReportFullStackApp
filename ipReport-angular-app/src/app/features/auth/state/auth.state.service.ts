import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { AuthState } from '../models/auth.models';

@Injectable({providedIn: 'root'})
export class AuthStateService {
  private readonly _authState$ = new BehaviorSubject<AuthState | undefined>(undefined);
  public readonly authState$ = this._authState$.asObservable();

  setAuthState(authState: AuthState): void {
    this._authState$.next(authState);
  }

  logout(): void {
    this._authState$.next(undefined);
  }
}
