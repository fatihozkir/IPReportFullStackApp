import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { AuthStateService } from '../../state/auth.state.service';
import { AuthDataService } from '../../services/auth.data.service';

@Component({
  selector: 'app-login-page',
  templateUrl: './login.html',
  styleUrl: './login.scss',
  standalone: false
})
export class LoginPage {
  private readonly _formBuilder = inject(FormBuilder);
  private readonly _authDataService = inject(AuthDataService);
  private readonly _authStateService = inject(AuthStateService);

  readonly form = this._formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });

  loginSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const {email, password} = this.form.controls;
    this._authDataService.login(email.value, password.value)
      .subscribe({
        next: (result) => {
          if (!result) return;
          this._authStateService.setAuthState({
            user: {id: result.userId, fullName: `${result.firstName} ${result.lastName}`},
            accessToken: result.accessToken,
            accessTokenExpiresAtUtc: result.accessTokenExpiresAtUtc
          });
          console.log('Login successful', result);
        },
        error: (error) => {
          console.error('Login failed', error);
        }
      });
  }
}
