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
import { ZamowienieFormularzComponent } from './pages/zamowienie-formularz/zamowienie-formularz.component';
import { SprzetyComponent } from './pages/sprzety/sprzety.component';
import { SprzetyFormularzComponent } from './pages/sprzety-formularz/sprzety-formularz.component';
import { straznikGuard } from './straznik.guard';
import { RejestracjaComponent } from './pages/rejestracja/rejestracja.component';
import { UzytkownicyComponent } from './pages/uzytkownicy/uzytkownicy.component';
import { pracownikGuard } from './pracownik.guard';

export const routes: Routes = [
  { 
    path: '',
    canActivate: [straznikGuard],
    children: [
      {
        path: '',
        pathMatch: 'full', 
        component: HomeComponent
      },
      { 
        path: 'zasoby', 
        canActivate: [pracownikGuard],
        children: [
          {
            path: '',
            component: ZasobyComponent,
          },
          {
            path: 'dodaj',
            component: ZasobyFormularzComponent
          }
        ]
      },
            { 
        path: 'uzytkownicy',
        canActivate: [pracownikGuard],
        children: [
          {
            path: '',
            component: UzytkownicyComponent,
          }
        ]
      },
      {
        path: 'zlecenia',
        children: [
          {
            path: '',
            component: ZleceniaComponent,
          },
          {
            path: 'dodaj',
            component: ZleceniaFormularzComponent
          },
          {
            path: 'wszystkie',
            component: ZlecenieWszystkieComponent
          }
        ]
      },
      {
        path: 'sprzety',
        canActivate: [pracownikGuard],
        children: [
          {
            path: '',
            component: SprzetyComponent
          },
          {
            path: 'dodaj',
            component: SprzetyFormularzComponent
          },
          {
            path: 'edytuj/:id',
            component: SprzetyFormularzComponent
          }
        ]
      },
      {
        path: 'zamowienia',
        canActivate: [pracownikGuard],
        children: [
          {
            path: '',
            component: ZamowieniaComponent,
          },
          {
            path: 'dodaj',
            component: ZamowienieFormularzComponent
          }
        ]
      },
      {
        path: 'wiadomosci/zlecenie/:id',
        component: ZlecenieChatComponent
      },
    ]
  },
  {
    path: 'logowanie',
    component: LoginComponent
  },
  {
    path: 'rejestracja',
    component: RejestracjaComponent
  },
];
