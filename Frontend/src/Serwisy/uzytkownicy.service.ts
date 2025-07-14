import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Uzytkownik } from '../Model/uzytkownik';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UzytkownicyService {

private baseUrl = `${environment.baseUrl}/api/uzytkownicy`;
constructor(private http: HttpClient) {}

getUserById(id: number): Observable<Uzytkownik> {
return this.http.get<Uzytkownik>(`${this.baseUrl}/${id}`);

}
}