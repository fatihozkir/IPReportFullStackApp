import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { map } from 'rxjs';

@Component({
  selector: 'app-detail-report-page',
  templateUrl: './detailReport.html',
  styleUrl: './detailReport.scss',
  standalone: false
})
export class DetailReportPage {
  private _activatedRoute = inject(ActivatedRoute);
  public activatedRouteId$ = this._activatedRoute.paramMap.pipe(map(params => params.get('id')));


}
