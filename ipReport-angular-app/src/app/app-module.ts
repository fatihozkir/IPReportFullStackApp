import { inject, NgModule, provideAppInitializer, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { httpErrorInterceptor } from './core/interceptors/errors/http.error.interceptor';
import { AuthSessionService } from './features/auth/services/auth.session.service';

@NgModule({
  declarations: [App],
  imports: [BrowserModule, AppRoutingModule],
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideAppInitializer(() =>
      inject(AuthSessionService).restoreSession()
    ),
    provideHttpClient(withInterceptors([
      authInterceptor,
      httpErrorInterceptor
    ]))
  ],
  bootstrap: [App],
})
export class AppModule {
}
