import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Uzytkownik } from '../Model/uzytkownik';
import { environment } from '../environments/environment';
import { UzytkownikDTO } from '../Model/uzytkownikDTO';

@Injectable({
  providedIn: 'root'
})
export class UzytkownicyService {

  private baseUrl = `${environment.baseUrl}/api/uzytkownicy`;

  constructor(private http: HttpClient) {}

  getUserById(id: number): Observable<Uzytkownik> {
    return this.http.get<Uzytkownik>(`${this.baseUrl}/${id}`);
  }

  getUzytkownicyPosortowani(): Observable<Uzytkownik[]> {
    return this.http.get<Uzytkownik[]>(`${this.baseUrl}`);
  }

  getWszyscyUzytkownicy(): Observable<Uzytkownik[]> {
    return this.http.get<Uzytkownik[]>(`${this.baseUrl}/wszyscy`);
  }

  getLiczbaUzytkownikow(): Observable<number> {
    return this.http.get<number>(`${this.baseUrl}/liczba`);
  }

  dodajUzytkownika(dto: UzytkownikDTO): Observable<Uzytkownik> {
    return this.http.post<Uzytkownik>(`${this.baseUrl}`, dto);
  }

  aktualizujUzytkownika(id: number, dto: UzytkownikDTO): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, dto);
  }

  usunUzytkownika(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

}