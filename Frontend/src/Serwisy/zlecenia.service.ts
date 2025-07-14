import { HttpClient, HttpResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Zlecenie } from '../Model/zlecenie';
import { StatusZlecenia } from '../Model/status-zlecenia';
import { ZleceniePostDTO } from '../Model/zleceniePostDTO';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ZleceniaService {
  private apiUrl = `${environment.baseUrl}/api/zlecenia`;
  private readonly http = inject(HttpClient);

  constructor() {}

  getWszystkie(): Observable<Zlecenie[]> {
    return this.http.get<Zlecenie[]>(this.apiUrl);
  }

  getLiczbaZlecen(): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/liczba`);
  }

  getZleceniePoId(id: number): Observable<Zlecenie> {
  return this.http.get<Zlecenie>(`${this.apiUrl}/${id}`); //?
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

  aktualizujZlecenie(id: number, zlecenie: ZleceniePostDTO): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, zlecenie);
  }

  dodajZlecenie(zlecenie: ZleceniePostDTO): Observable<any> {
    return this.http.post(`${this.apiUrl}`, zlecenie);
  }

}
