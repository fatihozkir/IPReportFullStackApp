import { NgModule } from '@angular/core';
import { IPReportsRoutingModule } from './ipReports.routing.module';
import { SharedModule } from '../../shared/modules/shared.module';
import { SavedReportsPage } from './components/savedReports/savedReports';
import { AppCoreModule } from '../../core/app.core.module';
import { CreateReportPage } from './components/create/createReport';
import { DetailReportPage } from './components/detail/detailReport';
import { IPReportDataService } from './services/ipReport.data.service';

@NgModule({
  declarations: [SavedReportsPage, CreateReportPage, DetailReportPage],
  imports: [
    AppCoreModule,
    SharedModule,
    IPReportsRoutingModule
  ],
  providers: [
    IPReportDataService
  ],
})
export class IPReportsModule {
}
