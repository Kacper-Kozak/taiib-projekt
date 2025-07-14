import { TestBed } from '@angular/core/testing';

import { UzytkownicyService } from './uzytkownicy.service';

describe('UzytkownicyService', () => {
  let service: UzytkownicyService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(UzytkownicyService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
