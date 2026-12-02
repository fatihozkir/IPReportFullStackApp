import { Component, DestroyRef, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthStateService } from '../../state/auth.state.service';
import { matchingPasswords } from '../../statics/auth.validators';
import { AuthDataService } from '../../services/auth.data.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-registration-page',
  templateUrl: './registration.html',
  styleUrl: './registration.scss',
  standalone: false
})
export class RegistrationPage {
  private readonly _destroyRef = inject(DestroyRef);
  private readonly _formBuilder = inject(FormBuilder);
  private readonly _authDataService = inject(AuthDataService);
  private readonly _router = inject(Router);
  private readonly _toasterService = inject(ToasterService);

  public hidePassword = true;
  public hideConfirmPassword = true;

  readonly form = this._formBuilder.nonNullable.group({
    firstName: ['', [Validators.required, Validators.minLength(2)]],
    lastName: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    confirmPassword: ['', Validators.required]
  }, {validators: matchingPasswords});

  registerSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const {firstName, lastName, password, email} = this.form.getRawValue();
    this._authDataService.register({
      firstName: firstName,
      lastName: lastName,
      email: email,
      password: password
    })
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe({
        next: (result) => {
          if (!result) return;
          this._toasterService.success('User Registered successfully! Please login to continue from the login screen');
          this._router.navigate(['/login']);
        },
        error: (error) => {
          this._toasterService.error(error.error?.detail || 'User Registration failed');
        }
      });
  }

  togglePassword() {
    this.hidePassword = !this.hidePassword;
  }

  toggleConfirmPassword() {
    this.hideConfirmPassword = !this.hideConfirmPassword;
  }
}
