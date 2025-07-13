import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Route, RouterLink } from '@angular/router';
import { TokenService } from '../../../Serwisy/token.service';

@Component({
  selector: 'app-home',
  imports: [CommonModule, RouterLink],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent {
  title = 'Frontend';
  czyKlient: boolean = false;
  czyPracownik: boolean = false;
  isLoggedIn: boolean = false;
  userName: string | null = null;

  constructor(
    private tokenService: TokenService,
  ) {}

  ngOnInit(): void {
    this.isLoggedIn = this.tokenService.isLoggedIn();
    
    if (this.isLoggedIn) {
      this.czyKlient = this.tokenService.isClient();
      this.czyPracownik = this.tokenService.isEmployee();
      this.userName = this.tokenService.getUserName();
      
      console.log('Zalogowany użytkownik:', this.userName);
    } else {

    }
  }

  logout(): void {
    this.tokenService.setToken(null);

  }
}
