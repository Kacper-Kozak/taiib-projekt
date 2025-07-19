import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZasobyFormularzComponent } from './zasoby-formularz.component';

describe('ZasobyFormularzComponent', () => {
  let component: ZasobyFormularzComponent;
  let fixture: ComponentFixture<ZasobyFormularzComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZasobyFormularzComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ZasobyFormularzComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
