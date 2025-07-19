import { Component, OnInit } from '@angular/core';
import { Zasob } from '../../../Model/zasob';
import { finalize } from 'rxjs/operators';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ZasobyService } from '../../../Serwisy/zasoby.service';
import { Router, RouterLink } from '@angular/router';
@Component({
  selector: 'app-zasoby',
  imports: [FormsModule, CommonModule, RouterLink],
  templateUrl: './zasoby.component.html',
  styleUrl: './zasoby.component.css'
})
export class ZasobyComponent implements OnInit {
 zasoby: Zasob[] = [];
  isLoading = false;
  minimalnyStanFilter: number | null = null;
  liczbaTypow: number | null = null;
  sumaIlosci: number | null = null;
  errorMsg: string | null = null;

  constructor(private zasobyService: ZasobyService, public router: Router) {}

  ngOnInit(): void {
    this.loadAll();
    this.loadStats();
  }

  loadAll(): void {
    this.isLoading = true;
    this.errorMsg = null;
    this.zasobyService.getWszystkie()
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: data => this.zasoby = data,
        error: err => {
          console.error('Blad pobierania zasobow', err);
          this.errorMsg = 'Nie udalo sie pobrac zasobow.';
        }
      });
  }

  applyFilter(): void {
    if (this.minimalnyStanFilter == null) {
      this.loadAll();
    } else {
      this.isLoading = true;
      this.errorMsg = null;
      this.zasobyService.getPonizejStanu(this.minimalnyStanFilter)
        .pipe(finalize(() => this.isLoading = false))
        .subscribe({
          next: data => this.zasoby = data,
          error: err => {
            console.error('Blad filtrowania zasobow', err);
            this.errorMsg = 'Nie udalo sie pobrac zasobow ponizej zadanego stanu.';
          }
        });
    }
  }

  loadStats(): void {
    this.zasobyService.getLiczbaTypow().subscribe({
      next: n => this.liczbaTypow = n,
      error: err => console.error('Blad pobierania liczby typow zasobow', err)
    });
    this.zasobyService.getSumarycznaIlosc().subscribe({
      next: s => this.sumaIlosci = s,
      error: err => console.error('Blad pobierania sumy ilosci zasobow', err)
    });
  }
}
