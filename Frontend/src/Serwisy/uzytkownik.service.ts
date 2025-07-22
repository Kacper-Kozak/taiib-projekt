import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { Zalogowany } from '../Model/zalogowany.model';
import { TokenService } from './token.service';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UzytkownikService {

  private apiUrl = `${environment.baseUrl}/api/uzytkownicy`;

  constructor(private http: HttpClient, private tokenService: TokenService) {}

  login(nazwa: string, haslo: string): Observable<HttpResponse<Zalogowany>> {
    let body = { nazwa, haslo }
    return this.http.post<Zalogowany>(`${this.apiUrl}/login`, 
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

  utworz(nazwa: string, haslo: string) {
    let body = { nazwa, haslo }
    return this.http.post(`${this.apiUrl}`, 
      body,
      {
        headers: { 'Content-Type': "application/json" },
        observe: 'response'
      }
    );
  }
}
