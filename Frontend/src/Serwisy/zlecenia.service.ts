import { HttpClient, HttpResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Zlecenie } from '../Model/zlecenie';
import { StatusZlecenia } from '../Model/status-zlecenia';
import { ZleceniePostDTO } from '../Model/zleceniePostDTO';
@Injectable({
  providedIn: 'root'
})
export class ZleceniaService {
  private apiUrl = 'http://localhost:5219/api/zlecenia';
  private readonly http = inject(HttpClient);

  constructor() {}

  getWszystkie(): Observable<Zlecenie[]> {
    return this.http.get<Zlecenie[]>(this.apiUrl);
  }

  getLiczbaZlecen(): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/liczba`);
  }

  getZleceniaWgStatusu(status: StatusZlecenia): Observable<Zlecenie[]> {
    return this.http.get<Zlecenie[]>(`${this.apiUrl}/status?status=${status.toString()}`);
  }

  getZleceniaUzytkownika(uzytkownikId: number, jakoZleceniodawca: boolean): Observable<Zlecenie[]> {
    return this.http.get<Zlecenie[]>(`${this.apiUrl}/uzytkownik?uzytkownikId=${uzytkownikId}&jakoZleceniodawca=${jakoZleceniodawca}`);
  }

  usunZlecenie(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  aktualizujZlecenie(id: number, zlecenie: ZleceniePostDTO): Observable<HttpResponse<void>> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, zlecenie, { headers: { 'Content-Type': "application/json" }, observe: 'response' });
  }

  dodajZlecenie(zlecenie: ZleceniePostDTO): Observable<any> {
    console.log(JSON.stringify(zlecenie))
    return this.http.post(`${this.apiUrl}`, JSON.stringify(zlecenie), { headers: { 'Content-Type': "application/json" }, observe: 'response' });
  }

}
