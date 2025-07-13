import { TestBed } from '@angular/core/testing';

import { ZasobyService } from './zasoby.service';

describe('ZasobyService', () => {
  let service: ZasobyService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ZasobyService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
