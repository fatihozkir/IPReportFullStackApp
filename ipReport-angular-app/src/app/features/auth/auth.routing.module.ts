import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginPage } from './components/login/login';
import { RegistrationPage } from './components/registration/registration';
import { nonAuthGuard } from '../../core/guards/nonauth.guard';

const routes: Routes = [
  {path: 'login', component: LoginPage, canActivate:[nonAuthGuard], title: 'Login'},
  {path: 'register', component: RegistrationPage, canActivate:[nonAuthGuard], title: 'Create account'}
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AuthRoutingModule {
}
