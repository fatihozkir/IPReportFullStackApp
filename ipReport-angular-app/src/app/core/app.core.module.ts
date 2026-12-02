import { NgModule } from '@angular/core';
import { AppLayout } from './layouts/appLayout/app.layout.component';
import { RouterModule } from '@angular/router';
import { SharedModule } from '../shared/modules/shared.module';


@NgModule({
  imports: [
    SharedModule,
    RouterModule
  ],
  exports: [AppLayout],
  declarations: [AppLayout],
  providers: [],
})
export class AppCoreModule {
}
