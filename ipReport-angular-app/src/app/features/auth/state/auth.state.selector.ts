import { Injectable, inject } from '@angular/core';
import { distinctUntilChanged, map, shareReplay } from 'rxjs';
import { AuthStateService } from './auth.state.service';

@Injectable({providedIn: 'root'})
export class AuthStateSelector {
  private readonly authStateService = inject(AuthStateService);

  readonly currentUser$ = this.authStateService.authState$?.pipe(
    map(state => state?.user),
    distinctUntilChanged(),
    shareReplay({bufferSize: 1, refCount: true})
  );

  readonly accessToken$ = this.authStateService.authState$?.pipe(
    map(state => state?.accessToken),
    distinctUntilChanged(),
    shareReplay({bufferSize: 1, refCount: true})
  );

  readonly isAuthenticated$ = this.currentUser$?.pipe(
    map(user => !!user),
    distinctUntilChanged()
  );
}
