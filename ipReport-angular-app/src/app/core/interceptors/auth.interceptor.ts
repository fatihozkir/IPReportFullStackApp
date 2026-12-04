import { inject } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { switchMap, take } from 'rxjs';
import { AuthStateSelector } from '../../features/auth/state/auth.state.selector';


export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const authStateSelector = inject(AuthStateSelector);

  return authStateSelector.accessToken$.pipe(
    take(1),
    switchMap(accessToken => {
      const headers = accessToken && !request.headers.has('Authorization')
        ? request.headers.set('Authorization', `Bearer ${accessToken}`)
        : request.headers;

      return next(request.clone({
        headers,
        withCredentials: true
      }));
    })
  );
};
