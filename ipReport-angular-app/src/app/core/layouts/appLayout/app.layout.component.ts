import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthStateService } from '../../../features/auth/state/auth.state.service';
import { AuthStateSelector } from '../../../features/auth/state/auth.state.selector';
import { ToasterService } from '../../services/toaster.service';


@Component({
  selector: 'app-layout',
  templateUrl: './app.layout.component.html',
  styleUrl: './app.layout.component.scss',
  standalone: false
})
export class AppLayout {
  private readonly _authStateService = inject(AuthStateService);
  private readonly _authStateSelector = inject(AuthStateSelector);
  private readonly _toasterService = inject(ToasterService);
  private readonly _router = inject(Router);

  public readonly user$ = this._authStateSelector.currentUser$;

  logout() {
    this._authStateService.logout();
    this._toasterService.success('Logout successful');
    this._router.navigate(['/login']);
  }
}
