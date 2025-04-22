import { CommonModule } from '@angular/common';
import { Component } from '@angular/core'; //w przypadku błędów z importami wykonać npm install
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'Frontend';
  counter = 0;

  increment() {
    this.counter++;
  }
  decrement() {
    this.counter--;
  }
}

