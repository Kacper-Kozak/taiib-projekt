import { Component, inject } from '@angular/core';
import { ZasobyService } from '../../../Serwisy/zasoby.service';
import { TokenService } from '../../../Serwisy/token.service';
import { Router, RouterLink } from '@angular/router';
import { ZasobDTO } from '../../../Model/zasob-dto.model';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-zasoby-formularz',
  imports: [FormsModule, RouterLink],
  templateUrl: './zasoby-formularz.component.html',
  styleUrl: './zasoby-formularz.component.css'
})
export class ZasobyFormularzComponent {
  nazwa = '';
  ilosc = 1;
  uzytkownikId!: number;
  komunikat = '';

  constructor(
    private zasobyService: ZasobyService,
    private tokenService: TokenService,
    public router: Router
  ) {}
  
  ngOnInit(): void {
    this.uzytkownikId = this.tokenService.getUserId();
    console.log("ID użytkownika z tokena:", this.uzytkownikId);
  }

  dodajZasob(): void {
    if (!this.nazwa.trim()) {
      this.komunikat = 'Nazwa jest wymagana.';
      return;
    }

    const nowyZasob: ZasobDTO = {
      nazwa: this.nazwa,
      ilosc: this.ilosc
    };

    this.zasobyService.dodajZasob(nowyZasob).subscribe({
      next: () => this.router.navigate(['/zasoby']),
      error: err => this.komunikat = 'Błąd przy dodawaniu zasobu.'
    });
  }
}
