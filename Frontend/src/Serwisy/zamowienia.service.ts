import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Zamowienie } from '../Model/zamowienie';
import { environment } from '../environments/environment';
import { ZamowienieDTO } from '../Model/zamowienieDTO';


@Injectable({
  providedIn: 'root'
})
export class ZamowieniaService {

  private apiUrl = `${environment.baseUrl}/api/Zamowienia`;

  constructor(private http: HttpClient) { }

  pobierzWszystkie(): Observable<Zamowienie[]> {
    return this.http.get<Zamowienie[]>(this.apiUrl);
  }

  pobierzPoId(id: number): Observable<Zamowienie> {
    return this.http.get<Zamowienie>(`${this.apiUrl}/${id}`);
  }

  utworz(zam: Zamowienie): Observable<Zamowienie> {
    return this.http.post<Zamowienie>(this.apiUrl, zam);
  }

  edytuj(id: number, z: Zamowienie): Observable<Zamowienie> {
    return this.http.put<Zamowienie>(`${this.apiUrl}/${id}`, z);
  }

  usun(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  utworzZDto(zamowienieDTO: ZamowienieDTO): Observable<Zamowienie> {
  return this.http.post<Zamowienie>(this.apiUrl, zamowienieDTO);
}

}
