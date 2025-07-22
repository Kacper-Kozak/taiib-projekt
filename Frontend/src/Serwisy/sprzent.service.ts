import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Sprzet } from '../Model/sprzet';
import { SprzetDTO } from '../Model/sprzetDTO';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class SprzentService {
  private apiUrl = `${environment.baseUrl}/api/sprzet`;

  constructor(private http: HttpClient) {}

  pobierzWszystkie(): Observable<Sprzet[]> {
    return this.http.get<Sprzet[]>(this.apiUrl);
  }

  pobierzLiczbe(): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/liczba`);
  }

  pobierzPoId(id: number): Observable<Sprzet> {
    return this.http.get<Sprzet>(`${this.apiUrl}/${id}`);
  }

  dodaj(sprzetDTO: SprzetDTO): Observable<Sprzet> {
    return this.http.post<Sprzet>(this.apiUrl, sprzetDTO);
  }

  aktualizuj(id: number, sprzetDTO: SprzetDTO): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, sprzetDTO);
  }

  usun(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}