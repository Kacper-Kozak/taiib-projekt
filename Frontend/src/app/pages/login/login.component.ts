import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UzytkownikService } from '../../../Serwisy/uzytkownik.service';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  loginForm: FormGroup;
  isLoading = false;

  constructor(
    private fb: FormBuilder, 
    private uzytkownikSerwis: UzytkownikService,
    private router: Router
  ) {
    this.loginForm = this.fb.group({
      nazwa: ['', [Validators.required]],
      haslo: ['', [Validators.required, Validators.minLength(2)]]
    });
  }

  onSubmit(): void {
    if (this.loginForm.valid) {
      this.isLoading = true;
      this.uzytkownikSerwis.login(this.loginForm.get("nazwa")?.value, this.loginForm.get("haslo")?.value)
      .subscribe({
        next: () => {
          this.router.navigateByUrl('/');
        },
        error: (res: HttpErrorResponse) => {
          console.error(res);
          this.isLoading = false;
        
          let errorMsg = '';
          if (res.status == 0) {
            errorMsg = 'Nie uda�o si� po��czy� z serwerem';
          } else {
            errorMsg = res.statusText;
          }
        }
      });
    }
  }
}
