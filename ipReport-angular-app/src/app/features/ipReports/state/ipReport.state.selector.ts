import { Injectable, inject } from '@angular/core';
import { distinctUntilChanged, map, Observable, shareReplay } from 'rxjs';
import { IPReportStateService } from './ipReport.state.service';
import { OutputIPForensicsReportDto } from '../models/ipReport.models';


@Injectable({ providedIn: 'root' })
export class IPReportStateSelector {
  private readonly reportStateService = inject(IPReportStateService);

  public readonly editingIPReport$: Observable<OutputIPForensicsReportDto | undefined> = this.reportStateService.editingIPReport$.pipe(
    distinctUntilChanged(),
    shareReplay({ bufferSize: 1, refCount: true })
  );
}
