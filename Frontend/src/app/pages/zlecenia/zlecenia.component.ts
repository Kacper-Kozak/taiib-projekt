import { Component, inject, OnInit } from '@angular/core';
import { Zlecenie } from '../../../Model/zlecenie';
import { ZleceniaService } from '../../../Serwisy/zlecenia.service';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TokenService } from '../../../Serwisy/token.service';

@Component({
  selector: 'app-zlecenia',
  imports: [CommonModule, RouterLink],
  templateUrl: './zlecenia.component.html',
  styleUrl: './zlecenia.component.css'
})
export class ZleceniaComponent implements OnInit {
 zlecenia: Zlecenie[] = [];
  uzytkownikId!: number;
  jakoZleceniodawca!: boolean;

  constructor(
    private zleceniaService: ZleceniaService, 
    private tokenService: TokenService) {}
    public router = inject(Router)

  ngOnInit(): void {
    console.log("ID w zlecenia:", this.tokenService.getUserId());
    this.uzytkownikId = this.tokenService.getUserId();

    if(this.tokenService.isEmployee()){
      this.jakoZleceniodawca = false;
    }else{
      this.jakoZleceniodawca = true;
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
}
