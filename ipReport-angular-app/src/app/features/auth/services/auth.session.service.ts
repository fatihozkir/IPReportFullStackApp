import { inject, Injectable } from '@angular/core';
import { catchError, map, Observable, of, tap } from 'rxjs';
import { AuthDataService } from './auth.data.service';
import { AuthStateService } from '../state/auth.state.service';
import { OutputLoginResultDto } from '../models/auth.models';

@Injectable({providedIn: 'root'})
export class AuthSessionService {
  private readonly _authDataService = inject(AuthDataService);
  private readonly _authStateService = inject(AuthStateService);

  restoreSession(): Observable<void> {
    return this._authDataService.refresh().pipe(
      tap(result => this.setAuthenticationState(result)),
      map(() => undefined),
      catchError(() => {
        this._authStateService.logout();
        return of(undefined);
      })
    );
  }

  logout(): Observable<void> {
    return this._authDataService.logout().pipe(
      catchError(() => of(undefined)),
      tap(() => this._authStateService.logout())
    );
  }

  private setAuthenticationState(result: OutputLoginResultDto): void {
    this._authStateService.setAuthState({
      user: {
        id: result.userId,
        fullName: `${result.firstName} ${result.lastName}`
      },
      accessToken: result.accessToken,
      accessTokenExpiresAtUtc: new Date(result.accessTokenExpiresAtUtc)
    });
  }
}
