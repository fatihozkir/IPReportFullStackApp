import { AbstractControl, FormBuilder, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { StringHelper } from '../../../shared/utils/string.helper';

export class IPReportForm {
  private static ipAddressValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
    const value = String(control.value ?? '').trim();
    if (!value) return null;
    return StringHelper.IsValidIPAddress(value) ? null : {invalidIpAddress: true};
  };

  static form = (formBuilder: FormBuilder) => {
    return formBuilder.nonNullable.group({
      maxAgeInDays: [90, [Validators.required, Validators.min(1), Validators.max(365)]],
      ipAddress: ['8.8.8.8', [Validators.required, this.ipAddressValidator]]
    });
  }
}
