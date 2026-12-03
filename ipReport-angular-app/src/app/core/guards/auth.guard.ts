import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map, take } from 'rxjs';
import { AuthStateSelector } from '../../features/auth/state/auth.state.selector';

export const authGuard: CanActivateFn = (_route, state) => {
  const authStateSelector = inject(AuthStateSelector);
  const router = inject(Router);

  return authStateSelector.isAuthenticated$.pipe(
    take(1),
    map(isAuthenticated => isAuthenticated ? true : router.createUrlTree(['/login'], {queryParams: {returnUrl: state.url}}))
  );
};
