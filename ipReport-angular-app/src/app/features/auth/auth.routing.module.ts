import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginPage } from './components/login/login';
import { RegistrationPage } from './components/registration/registration';

const routes: Routes = [
  {path: 'login', component: LoginPage, title: 'Login'},
  {path: 'register', component: RegistrationPage, title: 'Create account'}
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AuthRoutingModule {
}
