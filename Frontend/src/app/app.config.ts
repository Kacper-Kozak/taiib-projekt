import { ApplicationConfig, importProvidersFrom, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';
import { JwtModule } from '@auth0/angular-jwt';

export function getToken() {
  return localStorage.getItem('token-jwt');
}

export const appConfig: ApplicationConfig = {
  providers: [provideZoneChangeDetection({ eventCoalescing: true }), 
    provideRouter(routes),
    importProvidersFrom(
      JwtModule.forRoot({
        config: {
          tokenGetter: getToken,
          allowedDomains: ['localhost:5219', 'taiib-dbkgk-b5fef6c2b6gxaqgc.polandcentral-01.azurewebsites.net'],
          disallowedRoutes: ['localhost:5219/api/uzytkownicy/logowanie', 'taiib-dbkgk-b5fef6c2b6gxaqgc.polandcentral-01.azurewebsites.net/uzytkownicy/logowanie']
        }
      })
    ),
    provideHttpClient(
      withInterceptorsFromDi()
    )
  ]
};
