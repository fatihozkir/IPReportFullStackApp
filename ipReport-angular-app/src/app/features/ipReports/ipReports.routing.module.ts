import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AppLayout } from '../../core/layouts/appLayout/app.layout.component';
import { SavedReportsPage } from './components/savedReports/savedReports';
import { CreateReportPage } from './components/create/createReport';


const routes: Routes = [
  {
    path: '',
    component: AppLayout,
    children: [
      {path: 'create', component: CreateReportPage, title: 'Create report'},
      {path: 'saved', component: SavedReportsPage, title: 'Saved reports'},
      {path: '', pathMatch: 'full', redirectTo: 'new'}
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class IPReportsRoutingModule {
}
