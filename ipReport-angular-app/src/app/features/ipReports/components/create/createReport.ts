import { Component, DestroyRef, inject } from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ToasterService } from '../../../../core/services/toaster.service';
import { IPReportForm } from '../../statics/ipReport.form';
import { IPReportDataService } from '../../services/ipReport.data.service';
import { OutputIPForensicsReportDto } from '../../models/ipReport.models';
import { Router } from '@angular/router';
import { BehaviorSubject, finalize } from 'rxjs';

@Component({
  selector: 'app-create-report-page',
  templateUrl: './createReport.html',
  styleUrl: './createReport.scss',
  standalone: false
})
export class CreateReportPage {
  private readonly _formBuilder = inject(FormBuilder);
  private readonly _ipReportDataService = inject(IPReportDataService);
  private readonly _toasterService = inject(ToasterService);
  private readonly _destroyRef = inject(DestroyRef);
  private readonly _router = inject(Router);

  public readonly form = IPReportForm.form(this._formBuilder);
  public generating$ = new BehaviorSubject(false);

  submitGenerateReport() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const {maxAgeInDays, ipAddress} = this.form.getRawValue();
    this.generating$.next(true);
    this._ipReportDataService.generateReport({
      ipAddress: ipAddress,
      maxAgeInDays: maxAgeInDays
    }).pipe(takeUntilDestroyed(this._destroyRef), finalize(() => this.generating$.next(false)))
      .subscribe({
        next: (result: OutputIPForensicsReportDto) => {
          if (!result) return;
          this._toasterService.success(`IP Address: ${result.ipAddress}. Report generated successfully.`)
          this._router.navigate(['/reports/saved', result.id]);
        },
        error: (error) => {
          this.generating$.next(false)
          this._toasterService.error(error?.error?.detail || 'Failed to generate report')
          console.error(error);
        }
      });
  }
}
