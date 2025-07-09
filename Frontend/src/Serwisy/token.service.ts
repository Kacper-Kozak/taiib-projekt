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

  constructor(router: Router) { 
    const token = getToken();
    if(token == null) {
      this.tokenSubject.next(false);
      router.navigateByUrl('/login');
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
}