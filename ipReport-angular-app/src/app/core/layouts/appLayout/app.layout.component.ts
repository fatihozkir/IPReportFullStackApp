import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthStateService } from '../../../features/auth/state/auth.state.service';
import { AuthStateSelector } from '../../../features/auth/state/auth.state.selector';


@Component({
  selector: 'app-layout',
  templateUrl: './app.layout.component.html',
  styleUrl: './app.layout.component.scss',
  standalone: false
})
export class AppLayout {
  private readonly authStateService = inject(AuthStateService);
  private readonly authStateSelector = inject(AuthStateSelector);
  private readonly router = inject(Router);

  public readonly user$ = this.authStateSelector.currentUser$;

  logout() {
    this.authStateService.logout();
    this.router.navigate(['/login']);
  }
}
