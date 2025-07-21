import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SprzetyFormularzComponent } from './sprzety-formularz.component';

describe('SprzetyFormularzComponent', () => {
  let component: SprzetyFormularzComponent;
  let fixture: ComponentFixture<SprzetyFormularzComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SprzetyFormularzComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SprzetyFormularzComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
