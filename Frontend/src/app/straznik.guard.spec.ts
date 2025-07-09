import { TestBed } from '@angular/core/testing';
import { CanActivateFn } from '@angular/router';

import { straznikGuard } from './straznik.guard';

describe('straznikGuard', () => {
  const executeGuard: CanActivateFn = (...guardParameters) => 
      TestBed.runInInjectionContext(() => straznikGuard(...guardParameters));

  beforeEach(() => {
    TestBed.configureTestingModule({});
  });

  it('should be created', () => {
    expect(executeGuard).toBeTruthy();
  });
});
