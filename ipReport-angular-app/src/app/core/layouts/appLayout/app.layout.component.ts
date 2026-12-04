import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthStateSelector } from '../../../features/auth/state/auth.state.selector';
import { ToasterService } from '../../services/toaster/toaster.service';
import { take } from 'rxjs';
import { AuthSessionService } from '../../../features/auth/services/auth.session.service';


@Component({
  selector: 'app-layout',
  templateUrl: './app.layout.component.html',
  styleUrl: './app.layout.component.scss',
  standalone: false
})
export class AppLayout {
  private readonly _authSessionService = inject(AuthSessionService);
  private readonly _authStateSelector = inject(AuthStateSelector);
  private readonly _toasterService = inject(ToasterService);
  private readonly _router = inject(Router);

  public readonly user$ = this._authStateSelector.currentUser$;

  logout() {
    this._authSessionService.logout()
      .pipe(take(1))
      .subscribe(() => {
        this._toasterService.success('Logout successful');
        this._router.navigate(['/login']);
      });

  }
}
