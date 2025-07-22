import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZamowienieFormularzComponent } from './zamowienie-formularz.component';

describe('ZamowienieFormularzComponent', () => {
  let component: ZamowienieFormularzComponent;
  let fixture: ComponentFixture<ZamowienieFormularzComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZamowienieFormularzComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ZamowienieFormularzComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
