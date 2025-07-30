import { Component, OnInit } from '@angular/core';
import { Zasob } from '../../../Model/zasob';
import { finalize } from 'rxjs/operators';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ZasobyService } from '../../../Serwisy/zasoby.service';
import { Router, RouterLink } from '@angular/router';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { ZasobZmienModalComponent } from '../../components/zasob-zmien-modal/zasob-zmien-modal.component';
import { ZasobDTO } from '../../../Model/zasob-dto.model';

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

  constructor(private zasobyService: ZasobyService, public router: Router, private modalService: NgbModal) {}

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

  changeOne(id: number): void {
    const modalRef = this.modalService.open(ZasobZmienModalComponent);
    const zasob = this.zasoby.find(z => z.zasobId == id);

    if (zasob === undefined) return;
  
    modalRef.componentInstance.ilosc = zasob.ilosc;

    modalRef.result.then(
      (result) => {
        let updatedZasob = new ZasobDTO();
        updatedZasob.nazwa = zasob.nazwa
        updatedZasob.ilosc = result;

        this.zasobyService.aktualizujZasob(id, updatedZasob).subscribe({
          next: () => {
            this.loadAll();
            this.loadStats();
          },
          error: (error) => {
            console.error('Błąd podczas aktualizacji zasobu: ', error);
          }
        });
      }
    )
  }

  removeOne(id: number): void {
    if (confirm('Czy na pewno chcesz usunąć ten zasób?')) {
      this.zasobyService.usunZasob(id).subscribe(() => {
        this.zasoby = this.zasoby.filter(z => z.zasobId !== id);
        this.loadStats();
      });
    }
  }
}
