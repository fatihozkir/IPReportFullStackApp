import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { filter, map, switchMap } from 'rxjs';
import { IPReportDataService } from '../../services/ipReport.data.service';

@Component({
  selector: 'app-detail-report-page',
  templateUrl: './detailReport.html',
  styleUrl: './detailReport.scss',
  standalone: false
})
export class DetailReportPage {
  private _activatedRoute = inject(ActivatedRoute);
  public activatedRouteId$ = this._activatedRoute.paramMap.pipe(map(params => params.get('id')));
  private _ipReportDataService = inject(IPReportDataService);

  public report$ = this.activatedRouteId$.pipe(
    filter(id => !!id),
    map(id => parseInt(id ?? '')),
    switchMap(id => this._ipReportDataService.getReportById(id))
  );


}
