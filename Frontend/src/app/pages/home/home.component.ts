import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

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


ngOnInit(): void {
    // Tymczasowe przypisanie ról, docelowo można pobierać z AuthService
    this.czyKlient = true;     
    this.czyPracownik = true; 
  }
}
