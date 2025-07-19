import { Component } from '@angular/core';
import { Zasob } from '../../Model/zasob';
import { ZamowieniaService } from '../../Serwisy/zamowienia.service';
import { ZasobyService } from '../../Serwisy/zasoby.service';
import { Route, Router } from '@angular/router';
import { ZamowienieDTO } from '../../Model/zamowienieDTO';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-zamowienie-formularz',
  imports: [CommonModule, FormsModule],
  templateUrl: './zamowienie-formularz.component.html',
  styleUrl: './zamowienie-formularz.component.css'
})
export class ZamowienieFormularzComponent {

  dostepneZasoby: Zasob[] = [];
  zasobyWZamowieniu: number[] = [];
  data: string = '';
  ladowanie: boolean = false;
  blad: string = '';

  constructor(
    private zamowieniaService: ZamowieniaService,
    private zasobyService: ZasobyService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.pobierzDostepneZasoby();
    // Ustaw dzisiejszą datę jako domyślną
    const dzis = new Date();
    this.data = dzis.toISOString().split('T')[0];
  }

  pobierzDostepneZasoby(): void {
    this.zasobyService.getWszystkie().subscribe({
      next: (zasoby) => {
        this.dostepneZasoby = zasoby;
      },
      error: (error) => {
        console.error('Błąd podczas pobierania zasobów:', error);
        this.blad = 'Nie udało się pobrać listy zasobów';
      }
    });
  }

  czyZasobWybrany(zasobId: number): boolean {
    return this.zasobyWZamowieniu.includes(zasobId);
  }

  przerzucZasob(zasobId: number): void {
    const indeks = this.zasobyWZamowieniu.indexOf(zasobId);
    if (indeks > -1) {
      // Usuń zasób z zamówienia
      this.zasobyWZamowieniu.splice(indeks, 1);
    } else {
      // Dodaj zasób do zamówienia
      this.zasobyWZamowieniu.push(zasobId);
    }
  }

  utworzZamowienie(): void {
    this.blad = '';

    // Walidacja
    if (!this.data) {
      this.blad = 'Data jest wymagana';
      return;
    }

    if (this.zasobyWZamowieniu.length === 0) {
      this.blad = 'Wybierz co najmniej jeden zasób';
      return;
    }

    this.ladowanie = true;

    const zamowienieDTO: ZamowienieDTO = {
      data: new Date(this.data),
      zasobyId: this.zasobyWZamowieniu
    };

    this.zamowieniaService.utworzZDto(zamowienieDTO).subscribe({
      next: (noweZamowienie) => {
        console.log('Zamówienie utworzone:', noweZamowienie);
        this.router.navigate(['/zamowienia']);
      },
      error: (error) => {
        console.error('Błąd podczas tworzenia zamówienia:', error);
        this.blad = error.error?.message || 'Nie udało się utworzyć zamówienia';
        this.ladowanie = false;
      }
    });
  }

  anuluj(): void {
    this.router.navigate(['/zamowienia']);
  }

  pobierzNazweZasobu(zasobId: number): string {
    const zasob = this.dostepneZasoby.find(z => z.zasobId === zasobId);
    return zasob ? zasob.nazwa : 'Nieznany zasób';
  }
}
