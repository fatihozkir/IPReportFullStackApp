import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  {path: '', pathMatch: 'full', redirectTo: 'reports/create'},
  {
    path: '',
    loadChildren: () => import('./features/auth/auth.module').then(module => module.AuthModule)
  },
  {
    path: 'reports',
    loadChildren: () => import('./features/ipReports/ipReports.module').then(module => module.IPReportsModule)
  },
  {path: '**', redirectTo: 'reports/create'}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {
}
