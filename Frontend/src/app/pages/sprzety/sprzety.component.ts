import { Component, OnInit } from '@angular/core';
import { Sprzet } from '../../../Model/sprzet';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SprzentService } from '../../../Serwisy/sprzent.service';

@Component({
  selector: 'app-sprzety',
  imports: [CommonModule, RouterLink],
  templateUrl: './sprzety.component.html',
  styleUrl: './sprzety.component.css'
})
export class SprzetyComponent implements OnInit {
  sprzety: Sprzet[] = [];
  ladowanie: boolean = false;
  blad: string = '';

  constructor(private sprzetService: SprzentService) {}

  ngOnInit(): void {
    this.pobierzSprzety();
  }

  pobierzSprzety(): void {
    this.ladowanie = true;
    this.sprzetService.pobierzWszystkie().subscribe({
      next: (data) => {
        this.sprzety = data;
        this.ladowanie = false;
      },
      error: (error) => {
        console.error('Błąd podczas pobierania sprzętu:', error);
        this.blad = 'Nie udało się pobrać listy sprzętu';
        this.ladowanie = false;
      }
    });
  }

  usunSprzet(id: number): void {
    if (confirm('Czy na pewno chcesz usunąć ten sprzęt?')) {
      this.sprzetService.usun(id).subscribe({
        next: () => {
          this.sprzety = this.sprzety.filter(s => s.sprzetId !== id);
        },
        error: (error) => {
          console.error('Błąd podczas usuwania sprzętu:', error);
          this.blad = 'Nie udało się usunąć sprzętu';
        }
      });
    }
  }
}