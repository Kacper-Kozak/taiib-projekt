import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import { TokenService } from '../Serwisy/token.service';

export const pracownikGuard: CanActivateFn = (route, state) => {
  const tokenService = inject(TokenService);
  return tokenService.isEmployee();
};
