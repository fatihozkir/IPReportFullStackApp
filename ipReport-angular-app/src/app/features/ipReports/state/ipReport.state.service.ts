import { inject, Injectable } from '@angular/core';
import { BehaviorSubject, defer, Observable, tap } from 'rxjs';
import { IPReportDataService } from '../services/ipReport.data.service';
import { OutputIPForensicsReportDto } from '../models/ipReport.models';


@Injectable({providedIn: 'root'})
export class IPReportStateService {
  private readonly _reportDataService = inject(IPReportDataService);
  private readonly _editingIPReport$: BehaviorSubject<OutputIPForensicsReportDto | undefined> = new BehaviorSubject<OutputIPForensicsReportDto | undefined>(undefined);
  public readonly editingIPReport$: Observable<OutputIPForensicsReportDto | undefined> = this._editingIPReport$.asObservable();

  load(id: number) {
    defer(() => {
      return this._reportDataService.getReportById(id);
    }).pipe(
      tap(report => {
        if (!report) return;
        this._editingIPReport$.next(report);
      })
    ).subscribe();
  }
}
