import { Routes } from '@angular/router';
import { ZasobyComponent } from '../Zasoby/zasoby/zasoby.component';
import { HomeComponent } from './home/home.component';
import { LoginComponent } from './login/login.component';
import { ZleceniaComponent } from '../zlecenia/zlecenia.component';
import { ZleceniaFormularzComponent } from '../zlecenia-formularz/zlecenia-formularz.component';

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
