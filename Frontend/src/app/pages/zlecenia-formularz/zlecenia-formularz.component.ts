import { Component, inject, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, FormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ZleceniaService } from '../../../Serwisy/zlecenia.service';
import { TokenService } from '../../../Serwisy/token.service';
import { ZleceniePostDTO } from '../../../Model/zleceniePostDTO';

@Component({
  selector: 'app-zlecenia-formularz',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './zlecenia-formularz.component.html',
  styleUrl: './zlecenia-formularz.component.css'
})
export class ZleceniaFormularzComponent implements OnInit {
  opis = '';
  uzytkownikId!: number;
  komunikat = '';

  constructor(
    private zleceniaService: ZleceniaService,
    private tokenService: TokenService
  ) {}
  
  public router = inject(Router);

  ngOnInit(): void {
    this.uzytkownikId = this.tokenService.getUserId();
    console.log("ID użytkownika z tokena:", this.uzytkownikId);
  }

  dodajZlecenie(): void {
    if (!this.opis.trim()) {
      this.komunikat = 'Opis nie może być pusty.';
      return;
    }

    const noweZlecenie: ZleceniePostDTO = {
      opis: this.opis,
      status: 1,
      zleceniodawcaId: this.uzytkownikId,
      wykonawcaId: null
    };

    this.zleceniaService.dodajZlecenie(noweZlecenie).subscribe({
      next: () => this.router.navigate(['/zlecenia']),
      error: err => this.komunikat = 'Błąd przy dodawaniu zlecenia.'
    });
  }
}