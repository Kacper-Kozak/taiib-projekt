import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject } from 'rxjs';
import { getToken } from '../app/app.config';

@Injectable({
  providedIn: 'root'
})
export class TokenService {
  private readonly tokenSubject = new BehaviorSubject<boolean>(false);
  public token$ = this.tokenSubject.asObservable();

  constructor(private router: Router) { 
    const token = getToken();
    if(token == null) {
      this.tokenSubject.next(false);
      this.router.navigateByUrl('/logowanie');
    } else {
      this.tokenSubject.next(true);
    }
  }

  setToken(token: string | null): void {
    if(token == null) {
      localStorage.removeItem('token-jwt');
      this.tokenSubject.next(false);
    } else {
      localStorage.setItem('token-jwt', token);
      this.tokenSubject.next(true);
    }
  }

  private decodeToken(token: string): any {
    try {
      const payload = token.split('.')[1];
      const decoded = atob(payload);
      return JSON.parse(decoded);
    } catch (error) {
      console.error('Błąd dekodowania tokena:', error);
      return null;
    }
  }

  getTokenData(): any {
    const token = localStorage.getItem('token-jwt');
    if (!token) return null;
    
    return this.decodeToken(token);
  }

  hasRole(role: string): boolean {
    const tokenData = this.getTokenData();
    if (!tokenData || !tokenData.role) return false;
    
    if (Array.isArray(tokenData.role)) {
      return tokenData.role.includes(role);
    }
    return tokenData.role === role;
  }

  isClient(): boolean {
    return this.hasRole('Klient') ;
  }

  isEmployee(): boolean {
    return this.hasRole('Pracownik') ;
  }

  isLoggedIn(): boolean {
    const token = localStorage.getItem('token-jwt');
    if (!token) return false;
    
    const tokenData = this.getTokenData();
    if (!tokenData) return false;
    
    if (tokenData.exp && tokenData.exp * 1000 < Date.now()) {
      this.setToken(null); 
      return false;
    }
    
    return this.tokenSubject.value;
  }

  getUserName(): string | null {
    const tokenData = this.getTokenData();
    return tokenData?.sub || tokenData?.username || tokenData?.nazwa || null;
  }

  getUserId(): number {
    const tokenData = this.getTokenData();
    return tokenData?.nameid;
  }

}