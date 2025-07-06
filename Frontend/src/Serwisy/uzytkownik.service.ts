import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { Zalogowany } from '../Model/zalogowany.model';
import { TokenService } from './token.service';

@Injectable({
  providedIn: 'root'
})
export class UzytkownikService {

  url: string = "http://localhost:5219";

  constructor(private http: HttpClient, private tokenService: TokenService) {}

  login(nazwa: string, haslo: string): Observable<HttpResponse<Zalogowany>> {
    let body = { nazwa, haslo }
    return this.http.post<Zalogowany>(`${this.url}/api/uzytkownicy/login`, 
      body,
      {
        headers: { 'Content-Type': "application/json" },
        observe: 'response'
      }
    ).pipe(
      tap(res => {
        console.log(res);
        this.tokenService.setToken(res.body!.token);
      })
    );
  }
}
