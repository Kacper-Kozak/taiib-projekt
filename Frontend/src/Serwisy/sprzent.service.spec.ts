import { TestBed } from '@angular/core/testing';

import { SprzentService } from './sprzent.service';

describe('SprzetService', () => {
  let service: SprzentService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SprzentService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
