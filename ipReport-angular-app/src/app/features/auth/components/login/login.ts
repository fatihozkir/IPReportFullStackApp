import { Component, DestroyRef, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { AuthStateService } from '../../state/auth.state.service';
import { AuthDataService } from '../../services/auth.data.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-login-page',
  templateUrl: './login.html',
  styleUrl: './login.scss',
  standalone: false
})
export class LoginPage {
  private readonly _destroyRef = inject(DestroyRef);
  private readonly _formBuilder = inject(FormBuilder);
  private readonly _authDataService = inject(AuthDataService);
  private readonly _authStateService = inject(AuthStateService);
  private readonly _toasterService = inject(ToasterService);
  private readonly _router = inject(Router);

  public readonly form = this._formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });
  public hidePassword = true;

  togglePassword() {
    this.hidePassword = !this.hidePassword;
  }

  loginSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const {email, password} = this.form.getRawValue();
    this._toasterService.info('Logging in...');
    this._authDataService.login(email, password)
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe({
        next: (result) => {
          if (!result) return;
          this._authStateService.setAuthState({
            user: {id: result.userId, fullName: `${result.firstName} ${result.lastName}`},
            accessToken: result.accessToken,
            accessTokenExpiresAtUtc: result.accessTokenExpiresAtUtc
          });

          this._toasterService.success('Login successful');
          this._router.navigate(['/reports/create'])
        },
        error: (error) => {
          this._toasterService.error(error.error?.detail || 'Login failed');
        }
      });
  }
}
