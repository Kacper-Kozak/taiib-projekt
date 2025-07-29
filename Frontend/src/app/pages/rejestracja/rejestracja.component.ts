import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UzytkownicyService } from '../../../Serwisy/uzytkownicy.service';
import { UzytkownikService } from '../../../Serwisy/uzytkownik.service';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-rejestracja',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './rejestracja.component.html',
  styleUrl: './rejestracja.component.css'
})
export class RejestracjaComponent {
  registerForm: FormGroup;
  isLoading = false;
  errorMsg: string | null = null;

  constructor(
    private fb: FormBuilder, 
    private uzytkownikSerwis: UzytkownikService,
    private router: Router
  ) {
    this.registerForm = this.fb.group({
      nazwa: ['', [Validators.required]],
      haslo: ['', [Validators.required, Validators.minLength(2)]]
    });
  }

  onSubmit(): void {
    if (this.registerForm.valid) {
      this.isLoading = true;
      this.uzytkownikSerwis.utworz(this.registerForm.get("nazwa")?.value, this.registerForm.get("haslo")?.value)
      .subscribe({
        next: () => {
          this.router.navigateByUrl('/logowanie');
        },
        error: (res: HttpErrorResponse) => {
          console.error(res);
          this.isLoading = false;
        
          if (res.status == 0) {
            this.errorMsg = 'Nie udało się połączyć z serwerem';
          } else {
            this.errorMsg = res.error.detail;
          }
        }
      });
    }
  }
}
