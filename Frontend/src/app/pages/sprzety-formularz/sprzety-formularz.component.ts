import { Component, OnInit } from '@angular/core';
import { ZleceniaService } from '../../../Serwisy/zlecenia.service';
import { Router, ActivatedRoute } from '@angular/router';
import { Zlecenie } from '../../../Model/zlecenie';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SprzetDTO } from '../../../Model/sprzetDTO';
import { SprzentService } from '../../../Serwisy/sprzent.service';

@Component({
  selector: 'app-sprzety-formularz',
  imports: [CommonModule, FormsModule],
  templateUrl: './sprzety-formularz.component.html',
  styleUrl: './sprzety-formularz.component.css'
})
export class SprzetyFormularzComponent implements OnInit {
  sprzetDTO: SprzetDTO = {
    nazwa: '',
    typ: '',
    nrSeryjny: '',
    zlecenieId: 0
  };
  
  dostepneZlecenia: Zlecenie[] = [];
  ladowanie: boolean = false;
  blad: string = '';
  edytuje: boolean = false;
  sprzetId: number | null = null;

  constructor(
    private sprzetService: SprzentService,
    private zleceniaService: ZleceniaService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.pobierzDostepneZlecenia();
    
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.edytuje = true;
        this.sprzetId = +params['id'];
        this.pobierzSprzet(this.sprzetId);
      }
    });
  }

  pobierzDostepneZlecenia(): void {
    this.zleceniaService.getWszystkie().subscribe({
      next: (zlecenia) => {
        this.dostepneZlecenia = zlecenia;
      },
      error: (error) => {
        console.error('Błąd podczas pobierania zleceń:', error);
        this.blad = 'Nie udało się pobrać listy zleceń';
      }
    });
  }

  pobierzSprzet(id: number): void {
    this.ladowanie = true;
    this.sprzetService.pobierzPoId(id).subscribe({
      next: (sprzet) => {
        this.sprzetDTO = {
          nazwa: sprzet.nazwa,
          typ: sprzet.typ || '',
          nrSeryjny: sprzet.nrSeryjny || '',
          zlecenieId: sprzet.zlecenieId
        };
        this.ladowanie = false;
      },
      error: (error) => {
        console.error('Błąd podczas pobierania sprzętu:', error);
        this.blad = 'Nie udało się pobrać danych sprzętu';
        this.ladowanie = false;
      }
    });
  }

  zapiszSprzet(): void {
    this.blad = '';

    if (!this.sprzetDTO.nazwa?.trim()) {
      this.blad = 'Nazwa jest wymagana';
      return;
    }

    if (!this.sprzetDTO.zlecenieId || this.sprzetDTO.zlecenieId === 0) {
      this.blad = 'Wybierz zlecenie';
      return;
    }

    this.ladowanie = true;

    if (this.edytuje && this.sprzetId) {
      this.sprzetService.aktualizuj(this.sprzetId, this.sprzetDTO).subscribe({
        next: () => {
          console.log('Sprzęt zaktualizowany');
          this.router.navigate(['/sprzety']);
        },
        error: (error) => {
          console.error('Błąd podczas aktualizacji sprzętu:', error);
          this.blad = error.error?.message || 'Nie udało się zaktualizować sprzętu';
          this.ladowanie = false;
        }
      });
    } else {
      this.sprzetService.dodaj(this.sprzetDTO).subscribe({
        next: (nowySprzet) => {
          console.log('Sprzęt dodany:', nowySprzet);
          this.router.navigate(['/sprzety']);
        },
        error: (error) => {
          console.error('Błąd podczas dodawania sprzętu:', error);
          this.blad = error.error?.message || 'Nie udało się dodać sprzętu';
          this.ladowanie = false;
        }
      });
    }
  }


  anuluj(): void {
    this.router.navigate(['/sprzety']);
  }

  pobierzNazweZlecenia(zlecenieId: number): string {
    const zlecenie = this.dostepneZlecenia.find(z => z.zlecenieId === zlecenieId);
    return zlecenie ? `Zlecenie #${zlecenie.zlecenieId}` : 'Nieznane zlecenie';
  }
}