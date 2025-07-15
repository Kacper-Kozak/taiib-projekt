import { Component, inject, OnInit } from '@angular/core';
import { Zlecenie } from '../../../Model/zlecenie';
import { ZleceniaService } from '../../../Serwisy/zlecenia.service';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-zlecenia',
  imports: [CommonModule, RouterLink],
  templateUrl: './zlecenia.component.html',
  styleUrl: './zlecenia.component.css'
})
export class ZleceniaComponent implements OnInit {
 zlecenia: Zlecenie[] = [];
  uzytkownikId = 1; // Na sztywno, do zmiany po wdrożeniu autoryzacji
  jakoZleceniodawca = true;

  constructor(private zleceniaService: ZleceniaService) {}
  public router = inject(Router)
  ngOnInit(): void {
    this.pobierzZlecenia();
  }

  pobierzZlecenia(): void {
    this.zleceniaService.getZleceniaUzytkownika(this.uzytkownikId, this.jakoZleceniodawca)
      .subscribe(data => this.zlecenia = data);
  }

  usunZlecenie(id: number): void {
    if (confirm('Czy na pewno chcesz usunąć to zlecenie?')) {
      this.zleceniaService.usunZlecenie(id).subscribe(() => {
        this.zlecenia = this.zlecenia.filter(z => z.zlecenieId !== id);
      });
    }
  }

  przejdzDoChatu(zlecenieId: number): void {
    console.log("Przechodzenie do chatu");
    this.router.navigate([`/wiadomosci/zlecenie/${zlecenieId}`]);
  }
}
