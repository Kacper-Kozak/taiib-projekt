import { Component } from '@angular/core';
import { Zamowienie } from '../../../Model/zamowienie';
import { ZamowieniaService } from '../../../Serwisy/zamowienia.service';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-zamowienia',
  imports: [CommonModule, RouterLink],
  templateUrl: './zamowienia.component.html',
  styleUrl: './zamowienia.component.css'
})
export class ZamowieniaComponent {
  zamowienia: Zamowienie[] = [];
  uzytkownikId = 1; // Na sztywno, do zmiany po wdrożeniu autoryzacji

  constructor(private zamowieniaService: ZamowieniaService) {}

  ngOnInit(): void {
    this.pobierzZamowienia();
  }

  pobierzZamowienia(): void {
    this.zamowieniaService.pobierzWszystkie().subscribe(data => this.zamowienia = data);
  }

  usunZamowienie(id: number): void {
    if (confirm('Czy na pewno chcesz usunąć to zamowienie?')) {
      this.zamowieniaService.usun(id).subscribe(() => {
        this.zamowienia = this.zamowienia.filter(z => z.zamowienieId !== id);
      });
    }
  }
}
