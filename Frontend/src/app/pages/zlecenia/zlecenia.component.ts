import { Component, inject, OnInit } from '@angular/core';
import { Zlecenie } from '../../../Model/zlecenie';
import { ZleceniaService } from '../../../Serwisy/zlecenia.service';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TokenService } from '../../../Serwisy/token.service';
import { FormsModule } from '@angular/forms';
import { ZleceniePutDTO } from '../../../Model/zleceniePutDTO';
import { StatusZlecenia } from '../../../Model/status-zlecenia';

@Component({
  selector: 'app-zlecenia',
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './zlecenia.component.html',
  styleUrl: './zlecenia.component.css'
})
export class ZleceniaComponent implements OnInit {
 zlecenia: Zlecenie[] = [];
  uzytkownikId!: number;
  jakoZleceniodawca!: boolean;
  czyKlient: boolean = false;
  czyPracownik: boolean = false;
  statusZapisywania: { [key: number]: 'none' | 'saving' | 'success' | 'error' } = {};


  constructor(
    private zleceniaService: ZleceniaService, 
    private tokenService: TokenService) {}
    public router = inject(Router)

  ngOnInit(): void {
    console.log("ID w zlecenia:", this.tokenService.getUserId());
    this.uzytkownikId = this.tokenService.getUserId();

    if(this.tokenService.isEmployee()){
      this.jakoZleceniodawca = false;
      this.czyPracownik=true;
    }else{
      this.jakoZleceniodawca = true;
      this.czyKlient = true;

    }

    
      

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
  
  zapiszStatus(zlecenie: Zlecenie): void {
  if (!this.czyPracownik) {
    console.error('Tylko pracownik może zmieniać status zlecenia');
    return;
  }

  if (!zlecenie.zleceniodawcaId || !zlecenie.wykonawcaId) {
    console.error('Brak wymaganych danych do aktualizacji zlecenia');
    return;
  }
  this.statusZapisywania[zlecenie.zlecenieId] = 'saving';

  const zlecenieToUpdate: ZleceniePutDTO = {
    opis: zlecenie.opis,
    status: Number(zlecenie.status) as StatusZlecenia,
    zleceniodawcaId: zlecenie.zleceniodawcaId,
    wykonawcaId: zlecenie.wykonawcaId
  };

  this.zleceniaService.aktualizujZlecenie(zlecenie.zlecenieId, zlecenieToUpdate)
    .subscribe({
      next: (response) => {
        console.log('Status zlecenia został zaktualizowany');
        this.statusZapisywania[zlecenie.zlecenieId] = 'success';
        
        setTimeout(() => {
          this.statusZapisywania[zlecenie.zlecenieId] = 'none';
        }, 2000);
        
        this.pobierzZlecenia();
      },
      error: (error) => {
        console.error('Błąd podczas aktualizacji statusu:', error);
        this.statusZapisywania[zlecenie.zlecenieId] = 'error';
        
        setTimeout(() => {
          this.statusZapisywania[zlecenie.zlecenieId] = 'none';
        }, 3000);
        
        this.pobierzZlecenia();
      }
    });
}
}
