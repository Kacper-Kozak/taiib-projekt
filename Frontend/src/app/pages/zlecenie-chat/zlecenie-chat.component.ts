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
    private uzytkownicyService: UzytkownicyService
  ) {}

  ngOnInit(): void {
    this.zlecenieId = Number(this.route.snapshot.paramMap.get('id'));

    this.zleceniaService.getZleceniePoId(this.zlecenieId).pipe(
      switchMap(zlecenie => {
        this.zlecenie = zlecenie;
        this.loggedInUserId = zlecenie.zleceniodawcaId; //ToDo pobieranie id z autoryzacji

        this.uzytkownicyService.getUserById(zlecenie.zleceniodawcaId).subscribe(u => {
          this.zleceniodawcaNazwa = u.nazwa;
        });

        
        if (zlecenie.wykonawcaId !== null) {
          this.canSend = true;
          this.rozmowcaId = zlecenie.wykonawcaId;

          this.uzytkownicyService.getUserById(zlecenie.wykonawcaId).subscribe(u => {
            this.wykonawcaNazwa = u.nazwa;
          });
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