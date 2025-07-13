import { Routes } from '@angular/router';
import { ZasobyComponent } from './pages/zasoby/zasoby.component';
import { HomeComponent } from './pages/home/home.component';
import { LoginComponent } from './pages/login/login.component';
import { ZleceniaComponent } from './pages/zlecenia/zlecenia.component';
import { ZleceniaFormularzComponent } from './pages/zlecenia-formularz/zlecenia-formularz.component';

export const routes: Routes = [
  { 
    path: '', 
    pathMatch: 'full', 
    component: HomeComponent 
  },
  { 
    path: 'zasoby', 
    component: ZasobyComponent
  },
    {
    path: 'zlecenia',
    component: ZleceniaComponent
  },
      {
    path: 'zleceniaForm',
    component: ZleceniaFormularzComponent
  },
  {
    path: 'login',
    component: LoginComponent
  }
];
