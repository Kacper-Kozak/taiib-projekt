import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZleceniaFormularzComponent } from './zlecenia-formularz.component';

describe('ZleceniaFormularzComponent', () => {
  let component: ZleceniaFormularzComponent;
  let fixture: ComponentFixture<ZleceniaFormularzComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZleceniaFormularzComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ZleceniaFormularzComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
