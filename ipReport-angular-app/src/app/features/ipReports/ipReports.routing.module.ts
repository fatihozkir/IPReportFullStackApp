import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AppLayout } from '../../core/layouts/appLayout/app.layout.component';
import { SavedReportsPage } from './components/savedReports/savedReports';
import { CreateReportPage } from './components/create/createReport';
import { DetailReportPage } from './components/detail/detailReport';
import { authGuard } from '../../core/guards/auth.guard';


const routes: Routes = [
  {
    path: '',
    component: AppLayout,
    children: [
      {path: 'create', component: CreateReportPage, canActivate: [authGuard], title: 'Create report'},
      {path: 'saved', component: SavedReportsPage, canActivate: [authGuard], title: 'Saved reports'},
      {path: 'saved/:id', component: DetailReportPage, canActivate: [authGuard], title: 'Report details'},
      {path: '', pathMatch: 'full', redirectTo: 'create'}
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class IPReportsRoutingModule {
}
