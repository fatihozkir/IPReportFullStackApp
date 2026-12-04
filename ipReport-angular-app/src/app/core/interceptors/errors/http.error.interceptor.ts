import { inject } from '@angular/core';
import {
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { ToasterService } from '../../services/toaster.service';
import { AuthStateService } from '../../../features/auth/state/auth.state.service';
import { getErrorMessage } from './http.error.util';

export const httpErrorInterceptor: HttpInterceptorFn = (request, next) => {
  const router = inject(Router);
  const toasterService = inject(ToasterService);
  const authStateService = inject(AuthStateService);

  return next(request).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse)) {
        toasterService.error('An unexpected error occurred.');
        return throwError(() => error);
      }

      if (error.status === 401) {
        const returnUrl = router.url;
        authStateService.logout();
        if (returnUrl.startsWith('/login')) {
          toasterService.error(getErrorMessage(error));
        } else {
          router.navigate(['/login'], {
            queryParams: {
              returnUrl
            }
          });
        }
        return throwError(() => error);
      }
      toasterService.error(getErrorMessage(error));
      return throwError(() => error);
    })
  );
};
