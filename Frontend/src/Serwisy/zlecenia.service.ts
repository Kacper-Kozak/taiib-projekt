import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Zlecenie } from '../Model/zlecenie';
@Injectable({
  providedIn: 'root'
})
export class ZleceniaService {
  private apiUrl = 'http://localhost:5219/api/zlecenia';
  private readonly http = inject(HttpClient);

  constructor() {}

  getZleceniaUzytkownika(uzytkownikId: number, jakoZleceniodawca: boolean): Observable<Zlecenie[]> {
    return this.http.get<Zlecenie[]>(`${this.apiUrl}/uzytkownik?uzytkownikId=${uzytkownikId}&jakoZleceniodawca=${jakoZleceniodawca}`);
  }

  usunZlecenie(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  dodajZlecenie(zlecenie: any): Observable<any> {
    return this.http.post(`${this.apiUrl}`, zlecenie);
  }

}
