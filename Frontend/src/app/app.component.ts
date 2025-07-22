import { CommonModule } from '@angular/common';
import { Component, ElementRef, Renderer2 } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { NgbCollapseModule } from '@ng-bootstrap/ng-bootstrap';
import { TokenService } from '../Serwisy/token.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, CommonModule, NgbCollapseModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  isMenuCollapsed = true;
  isSideBarCollapsed = true;

  constructor(private renderer: Renderer2, private el: ElementRef, private router: Router, public tokenService: TokenService) {}

  clickListener = () => {};

  toggleSidebar(): void {
    this.isSideBarCollapsed = !this.isSideBarCollapsed;
    this.toggleClickListener();
  }

  toggleClickListener(): void {
    this.clickListener = this.renderer.listen('document', 'click', (event: MouseEvent) => {
      if (!this.isSideBarCollapsed) {
        const sidebarElement = this.el.nativeElement.querySelector('#sidebar');
        const togglerButton = this.el.nativeElement.querySelector('.navbar-toggler');
  
        if (!sidebarElement.contains(event.target) && !togglerButton.contains(event.target)) {
          this.isSideBarCollapsed = true;
        }
      } else {
        this.clickListener = () => {};
      }
    });
  }

  logout(): void {
    this.tokenService.setToken(null);
    this.router.navigate(['/logowanie']);
  }
}

