import { Routes } from '@angular/router';
import { ZasobyComponent } from './pages/zasoby/zasoby.component';
import { HomeComponent } from './pages/home/home.component';
import { LoginComponent } from './pages/login/login.component';
import { ZleceniaComponent } from './pages/zlecenia/zlecenia.component';
import { ZleceniaFormularzComponent } from './pages/zlecenia-formularz/zlecenia-formularz.component';
import { ZamowieniaComponent } from './pages/zamowienia/zamowienia.component';
import { ZlecenieChatComponent } from './pages/zlecenie-chat/zlecenie-chat.component';
import { ZlecenieWszystkieComponent } from './pages/zlecenie-wszystkie/zlecenie-wszystkie.component';
import { ZasobyFormularzComponent } from './pages/zasoby-formularz/zasoby-formularz.component';
import { ZamowienieFormularzComponent } from './zamowienie-formularz/zamowienie-formularz.component';

export const routes: Routes = [
  { 
    path: '', 
    pathMatch: 'full', 
    component: HomeComponent 
  },
  { 
    path: 'zasoby', 
    component: ZasobyComponent,
  },
  {
    path: 'zasoby/dodaj',
    component: ZasobyFormularzComponent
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
    path: 'wiadomosci/zlecenie/:id',
    component: ZlecenieChatComponent
  },
  {
    path: 'zamowienia',
    component: ZamowieniaComponent
  },
  {
    path: 'login',
    component: LoginComponent
  },
  {
    path: 'zlecenie-wszystkie',
    component: ZlecenieWszystkieComponent
  },
  
  { path: 'zamowienia/nowe', 
    component: ZamowienieFormularzComponent }
];
