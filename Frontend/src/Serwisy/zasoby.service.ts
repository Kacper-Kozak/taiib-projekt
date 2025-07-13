import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Zasob } from '../Model/zasob';
import { ZasobDTO } from '../Model/zasob-dto.model';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ZasobyService {

  private apiUrl = `${environment.baseUrl}/api/zasoby`;

  constructor(private http: HttpClient) { }

  getWszystkie(): Observable<Zasob[]> {
    return this.http.get<Zasob[]>(this.apiUrl);
  }

  getPonizejStanu(minimalnyStan: number): Observable<Zasob[]> {
    return this.http.get<Zasob[]>(`${this.apiUrl}/ponizej-stanu/${minimalnyStan}`);
  }

  getZasob(id: number): Observable<Zasob> {
    return this.http.get<Zasob>(`${this.apiUrl}/${id}`);
  }

  getLiczbaTypow(): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/ileTypow`);
  }

  getSumarycznaIlosc(): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/suma`);
  }

  dodajZasob(zasob: ZasobDTO): Observable<Zasob> {
    return this.http.post<Zasob>(this.apiUrl, zasob);
  }

  aktualizujZasob(id: number, zasob: ZasobDTO): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, zasob);
  }

  usunZasob(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
