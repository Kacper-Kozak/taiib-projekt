import { Component, OnInit } from '@angular/core';
import { Uzytkownik } from '../../../Model/uzytkownik';
import { UzytkownicyService } from '../../../Serwisy/uzytkownicy.service';
import { UzytkownikDTO } from '../../../Model/uzytkownikDTO';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-uzytkownicy',
  imports: [CommonModule, FormsModule],
  templateUrl: './uzytkownicy.component.html',
  styleUrl: './uzytkownicy.component.css'
})
export class UzytkownicyComponent implements OnInit {
 uzytkownicy: Uzytkownik[] = [];
  edytowanyUzytkownikId: number | null = null;
  komunikat: string | null = null;
  blad: string | null = null;

  constructor(private uzytkownicyService: UzytkownicyService) {}

  ngOnInit(): void {
    this.pobierzUzytkownikow();
  }

  pobierzUzytkownikow(): void {
    this.uzytkownicyService.getWszyscyUzytkownicy().subscribe({
      next: res => this.uzytkownicy = res,
      error: err => this.blad = 'Nie udało się pobrać użytkowników.'
    });
  }

  rozpocznijEdycje(id: number): void {
    this.edytowanyUzytkownikId = id;
    this.komunikat = null;
    this.blad = null;
  }

  anulujEdycje(): void {
    this.edytowanyUzytkownikId = null;
  }

  usunUzytkownika(id: number): void {
    if (confirm('Czy na pewno chcesz usunąć ten zasób?')) {
      this.uzytkownicyService.usunUzytkownika(id).subscribe({
        next: () => {
          this.komunikat = `Usunięto użytkownika`;
          this.pobierzUzytkownikow();
        },
        error: () => this.blad = 'Wystąpił błąd podczas usuwania.'
      })
    }
  }

  zapiszZmiany(uzytkownik: Uzytkownik): void {
    const dto: UzytkownikDTO = {
      nazwa: uzytkownik.nazwa,
      rola: uzytkownik.rola,
    };

    this.uzytkownicyService.aktualizujUzytkownika(uzytkownik.uzytkownikId, dto).subscribe({
      next: () => {
        this.komunikat = `Zaktualizowano użytkownika ${uzytkownik.nazwa}`;
        this.edytowanyUzytkownikId = null;
      },
      error: () => this.blad = 'Wystąpił błąd podczas zapisu zmian.'
    });
  }

  zmienRole(uzytkownik: Uzytkownik, nowaRola: number): void {
    uzytkownik.rola = nowaRola;
  }

  czyEdytowany(id: number): boolean {
    return this.edytowanyUzytkownikId === id;
  }
}
