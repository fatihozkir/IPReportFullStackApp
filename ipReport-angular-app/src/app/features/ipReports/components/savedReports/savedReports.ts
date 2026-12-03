import { Component, inject, OnInit } from '@angular/core';
import { IPReportDataService } from '../../services/ipReport.data.service';
import { DEFAULT_TAKE_COUNT } from '../../../../shared/consts/app.consts';
import { IpReportStatics } from '../../statics/ipReport.statics';
import { finalize, Observable, of, switchMap } from 'rxjs';
import { OutputIPForensicsReportDto } from '../../models/ipReport.models';
import { PageEvent } from '@angular/material/paginator';
import { InputPaginationRequestDto, OutputPaginationResponseDto } from '../../../../core/models/pagination.models';


@Component({
  selector: 'app-saved-reports-page',
  templateUrl: './savedReports.html',
  styleUrl: './savedReports.scss',
  standalone: false
})
export class SavedReportsPage implements OnInit {
  private readonly _ipReportDataService = inject(IPReportDataService);

  public readonly gridColumns = IpReportStatics.GRID_COLUMNS;
  public pageSize = DEFAULT_TAKE_COUNT;
  public ipReports$: Observable<OutputPaginationResponseDto<OutputIPForensicsReportDto>> = of({
    pageIndex: 1,
    pageSize: DEFAULT_TAKE_COUNT,
    totalCount: 0,
    items: [],
    totalPages: 0
  });
  public currentPageIndex = 0;
  public showSpinner = false;

  ngOnInit() {
    this.getPaginatedReports({
      pageIndex: this.currentPageIndex,
      pageSize: this.pageSize
    });
  }

  onPageChange($event: PageEvent) {
    this.currentPageIndex = $event?.pageIndex;
    this.pageSize = $event?.pageSize;

    this.getPaginatedReports({
      pageIndex: $event?.pageIndex,
      pageSize: $event?.pageSize
    });
  }

  getPaginatedReports(inputPaginationRequestDto: InputPaginationRequestDto) {
    this.showSpinner = true;
    this.ipReports$ = this._ipReportDataService.getPaginatedReports(inputPaginationRequestDto).pipe(finalize(() => this.showSpinner = false));
  }
}
