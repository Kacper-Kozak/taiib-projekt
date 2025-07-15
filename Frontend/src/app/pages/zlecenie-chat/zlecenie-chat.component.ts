import { AfterViewChecked, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { Wiadomosc } from '../../../Model/wiadomosc';
import { Uzytkownik } from '../../../Model/uzytkownik';
import { ActivatedRoute } from '@angular/router';
import { WiadomosciService } from '../../../Serwisy/wiadomosci.service';
import { UzytkownicyService } from '../../../Serwisy/uzytkownicy.service';
import { Zlecenie } from '../../../Model/zlecenie';
import { ZleceniaService } from '../../../Serwisy/zlecenia.service';
import { switchMap } from 'rxjs';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TokenService } from '../../../Serwisy/token.service';

@Component({
  selector: 'app-zlecenie-chat',
  imports: [CommonModule, FormsModule],
  templateUrl: './zlecenie-chat.component.html',
  styleUrl: './zlecenie-chat.component.css'
})
export class ZlecenieChatComponent implements OnInit {
 zlecenieId!: number;
  wiadomosci: Wiadomosc[] = [];
  nowaWiadomosc: string = '';
  zlecenie!: Zlecenie;

  loggedInUserId!: number;
  rozmowcaId?: number;

  zleceniodawcaNazwa!: string;
  wykonawcaNazwa?: string;

  canSend: boolean = false;

  constructor(
    private route: ActivatedRoute,
    private wiadomosciService: WiadomosciService,
    private zleceniaService: ZleceniaService,
    private uzytkownicyService: UzytkownicyService,
    private tokenService: TokenService
  ) {}

  ngOnInit(): void {
      console.log("ID w chat:", this.tokenService.getUserId())

    this.zlecenieId = Number(this.route.snapshot.paramMap.get('id'));

    const userIdStr = this.tokenService.getUserId();
    if (!userIdStr) {
      console.error('Brak identyfikatora użytkownika w tokenie');
      return;
    }

    this.loggedInUserId = Number(userIdStr);

    this.zleceniaService.getZleceniePoId(this.zlecenieId).pipe(
      switchMap(zlecenie => {
        this.zlecenie = zlecenie;

        // Ustawienie nazw użytkowników
        this.uzytkownicyService.getUserById(zlecenie.zleceniodawcaId).subscribe(u => {
          this.zleceniodawcaNazwa = u.nazwa;
        });

        if (zlecenie.wykonawcaId !== null) {
          this.uzytkownicyService.getUserById(zlecenie.wykonawcaId).subscribe(u => {
            this.wykonawcaNazwa = u.nazwa;
          });

          this.canSend = true;

          // Ustal rozmówcę jako „ten drugi”
          this.rozmowcaId = (this.loggedInUserId === zlecenie.zleceniodawcaId)
            ? zlecenie.wykonawcaId
            : zlecenie.zleceniodawcaId;
        } else {
          this.canSend = false;
        }

        return this.wiadomosciService.getMessagesByOrder(this.zlecenieId);
      })
    ).subscribe(msgs => {
      this.wiadomosci = msgs.sort((a, b) =>
        new Date(a.dataWyslania).getTime() - new Date(b.dataWyslania).getTime()
      );
    });
  }

  wyslijWiadomosc(): void {
    if (!this.nowaWiadomosc.trim() || !this.rozmowcaId) return;

    const now = new Date();

    this.wiadomosciService.sendMessage({
      tresc: this.nowaWiadomosc.trim(),
      nadawcaId: this.loggedInUserId,
      adresatId: this.rozmowcaId,
      zlecenieId: this.zlecenieId,
    }).subscribe({
      next: () => {
        this.nowaWiadomosc = '';
        this.odswiezWiadomosci();
      },
      error: err => console.error('Błąd wysyłania wiadomości', err)
    });
  }

  odswiezWiadomosci(): void {
    this.wiadomosciService.getMessagesByOrder(this.zlecenieId).subscribe(msgs => {
      this.wiadomosci = msgs.sort((a, b) =>
        new Date(a.dataWyslania).getTime() - new Date(b.dataWyslania).getTime()
      );
    });
  }

  getUserName(id: number): string {
    if (id === this.zlecenie.zleceniodawcaId) return this.zleceniodawcaNazwa;
    if (id === this.zlecenie.wykonawcaId) return this.wykonawcaNazwa ?? `Użytkownik #${id}`;
    return `Użytkownik #${id}`;
  }
} 