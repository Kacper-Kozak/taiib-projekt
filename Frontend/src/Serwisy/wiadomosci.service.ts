import { Injectable } from '@angular/core';
import { environment } from '../environments/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Wiadomosc } from '../Model/wiadomosc';
@Injectable({
  providedIn: 'root'
})
export class WiadomosciService {
private baseUrl = `${environment.baseUrl}/api/wiadomosci`;

constructor(private http: HttpClient) {}

  getMessagesByOrder(zlecenieId: number): Observable<Wiadomosc[]> {
  return this.http.get<Wiadomosc[]>(`${this.baseUrl}/zlecenie/${zlecenieId}`);
  }

  sendMessage(nadawcaId: number, adresatId: number, zlecenieId: number, tresc: string): Observable<void> {
  return this.http.post<void>(`${this.baseUrl}/wyslij?
    nadawcaId=${nadawcaId}
    &adresatId=${adresatId}
    &zlecenieId=${zlecenieId}`,
    tresc, { headers: { 'Content-Type': 'text/plain' }});
  }

  getMessagesBySender(nadawcaId: number): Observable<Wiadomosc[]> {
    return this.http.get<Wiadomosc[]>(`${this.baseUrl}/nadawca/${nadawcaId}`);
  }

  getMessagesByRecipient(adresatId: number): Observable<Wiadomosc[]> {
    return this.http.get<Wiadomosc[]>(`${this.baseUrl}/adresat/${adresatId}`);
  }

  getMessagesByZlecenie(zlecenieId: number): Observable<Wiadomosc[]> {
    return this.http.get<Wiadomosc[]>(`${this.baseUrl}/zlecenie/${zlecenieId}`);
  }

  getMessageById(id: number): Observable<Wiadomosc> {
    return this.http.get<Wiadomosc>(`${this.baseUrl}/${id}`);
  }

}
