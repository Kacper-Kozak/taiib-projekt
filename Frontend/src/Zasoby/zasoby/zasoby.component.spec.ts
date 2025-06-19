import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZasobyComponent } from './zasoby.component';

describe('ZasobyComponent', () => {
  let component: ZasobyComponent;
  let fixture: ComponentFixture<ZasobyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZasobyComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ZasobyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
