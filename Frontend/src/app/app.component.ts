import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Component, OnInit } from '@angular/core'; //w przypadku błędów z importami wykonać npm install
import { FormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule, FormsModule, RouterLink],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit{
  title = 'Frontend';
  czyKlient: boolean = false;
  czyPracownik: boolean = false;


ngOnInit(): void {
    // Tymczasowe przypisanie ról, docelowo można pobierać z AuthService
    this.czyKlient = true;     
    this.czyPracownik = true; 
  }

}

