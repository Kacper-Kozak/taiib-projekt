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

sendMessage(wiadomosc: {
  tresc: string;
  nadawcaId: number;
  adresatId: number;
  zlecenieId: number;
}): Observable<void> {
  const body = {
    tresc: wiadomosc.tresc,
    dataWyslania: new Date(),
    nadawcaId: wiadomosc.nadawcaId,
    adresatId: wiadomosc.adresatId,
    zlecenieId: wiadomosc.zlecenieId
  };

  return this.http.post<void>(`${this.baseUrl}`, body);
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
