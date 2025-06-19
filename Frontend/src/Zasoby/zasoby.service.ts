import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Zasob } from '../Model/zasob';

@Injectable({
  providedIn: 'root'
})
export class ZasobyService {

  private apiUrl = 'http://localhost:5219/api/Zasoby';
  private readonly http = inject(HttpClient);

  constructor() {}

  pobierzWszystkie(): Observable<Zasob[]> {
    return this.http.get<Zasob[]>(this.apiUrl);
  }

  pobierzPonizejStanu(minimalnyStan: number): Observable<Zasob[]> {
    return this.http.get<Zasob[]>(`${this.apiUrl}/ponizej-stanu/${minimalnyStan}`);
  }

  pobierzPoId(id: number): Observable<Zasob> {
    return this.http.get<Zasob>(`${this.apiUrl}/${id}`);
  }

  pobierzLiczbeTypow(): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/ileTypow`);
  }

  pobierzSumeIlosci(): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/suma`);
  }

//ToDo - dodać PUT, DELETE, POST

}
