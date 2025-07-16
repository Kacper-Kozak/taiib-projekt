import { Component, inject, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ZleceniaService } from '../../../Serwisy/zlecenia.service';
import { TokenService } from '../../../Serwisy/token.service';
import { Zlecenie } from '../../../Model/zlecenie';
import { ZleceniePutDTO } from '../../../Model/zleceniePutDTO';
import { StatusZlecenia } from '../../../Model/status-zlecenia';

@Component({
  selector: 'app-zlecenie-wszystkie',
  imports: [CommonModule, RouterLink],
  templateUrl: './zlecenie-wszystkie.component.html',
  styleUrl: './zlecenie-wszystkie.component.css'
})
export class ZlecenieWszystkieComponent implements OnInit {
  zlecenia: Zlecenie[] = [];
  uzytkownikId!: number;
  komunikat = '';

  constructor(
    private zleceniaService: ZleceniaService,
    private tokenService: TokenService
  ) {}

  public router = inject(Router);

  ngOnInit(): void {
    this.uzytkownikId = this.tokenService.getUserId();
    console.log("ID użytkownika z tokena:", this.uzytkownikId);
    this.pobierzWszystkieZlecenia();
  }

  pobierzWszystkieZlecenia(): void {
    this.zleceniaService.getWszystkie().subscribe({
      next: (data) => {
        this.zlecenia = data;
        console.log("Pobrano zlecenia:", data);
      },
      error: (err) => {
        this.komunikat = 'Błąd przy pobieraniu zleceń.';
        console.error('Błąd:', err);
      }
    });
  }

  przyjmijZlecenie(zlecenie: Zlecenie): void {
    let komunikatPotwierdzenia = 'Czy na pewno chcesz przyjąć to zlecenie?';
    
    // Jeśli zlecenie ma już wykonawcę, zmień komunikat
    if (zlecenie.wykonawcaId && zlecenie.wykonawcaId !== this.uzytkownikId) {
      komunikatPotwierdzenia = 'To zlecenie już ma wykonawcę. Czy chcesz je przejąć?';
    }
    
    if (confirm(komunikatPotwierdzenia)) {
      // Sprawdź czy użytkownik nie jest zleceniodawcą
      if (zlecenie.zleceniodawcaId === this.uzytkownikId) {
        this.komunikat = 'Nie możesz przyjąć własnego zlecenia.';
        return;
      }

      // Sprawdź czy użytkownik nie jest już wykonawcą
      if (zlecenie.wykonawcaId === this.uzytkownikId) {
        this.komunikat = 'Jesteś już wykonawcą tego zlecenia.';
        return;
      }

      const statusMapping: { [key: string]: StatusZlecenia } = {
        'Nowe': StatusZlecenia.Nowe,
        'WTrakcie': StatusZlecenia.WTrakcie,
        'Zakonczone': StatusZlecenia.Zakonczone
      };


      const zaktualizowaneZlecenie: ZleceniePutDTO = {
        opis: zlecenie.opis,
        status: statusMapping[zlecenie.status] || StatusZlecenia.Nowe,
        zleceniodawcaId: zlecenie.zleceniodawcaId,
        wykonawcaId: this.uzytkownikId
      };

      this.zleceniaService.aktualizujZlecenie(zlecenie.zlecenieId, zaktualizowaneZlecenie).subscribe({
        next: () => {
          if (zlecenie.wykonawcaId && zlecenie.wykonawcaId !== this.uzytkownikId) {
            this.komunikat = 'Zlecenie zostało przejęte od poprzedniego wykonawcy!';
          } else {
            this.komunikat = 'Zlecenie zostało przyjęte!';
          }
          this.pobierzWszystkieZlecenia(); // Odśwież listę
        },
        error: (err) => {
          this.komunikat = 'Błąd przy przyjmowaniu zlecenia.';
          console.error('Błąd:', err);
        }
      });
    }
  }

  przejdzDoChatu(zlecenieId: number): void {
    console.log("Przechodzenie do chatu");
    this.router.navigate([`/wiadomosci/zlecenie/${zlecenieId}`]);
  }

  // Sprawdź czy użytkownik może przyjąć/przejąć zlecenie
  czyMozeZajacSieZleceniem(zlecenie: Zlecenie): boolean {
    return zlecenie.zleceniodawcaId !== this.uzytkownikId && 
           zlecenie.wykonawcaId !== this.uzytkownikId;
  }
}