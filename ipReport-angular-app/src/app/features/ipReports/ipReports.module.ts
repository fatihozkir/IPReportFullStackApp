import { NgModule } from '@angular/core';
import { IPReportsRoutingModule } from './ipReports.routing.module';
import { SharedModule } from '../../shared/modules/shared.module';
import { SavedReportsPage } from './components/savedReports/savedReports';
import { AppCoreModule } from '../../core/app.core.module';
import { CreateReportPage } from './components/create/createReport';

@NgModule({
  declarations: [SavedReportsPage, CreateReportPage],
  imports: [
    AppCoreModule,
    SharedModule,
    IPReportsRoutingModule
  ]
})
export class IPReportsModule {
}
