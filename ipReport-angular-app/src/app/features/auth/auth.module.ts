import { NgModule } from '@angular/core';
import { LoginPage } from './components/login/login';
import { SharedModule } from '../../shared/modules/shared.module';
import { AuthRoutingModule } from './auth.routing.module';
import { RegistrationPage } from './components/registration/registration';

@NgModule({
  declarations: [LoginPage, RegistrationPage],
  imports: [
    SharedModule,
    AuthRoutingModule
  ]
})
export class AuthModule {
}
