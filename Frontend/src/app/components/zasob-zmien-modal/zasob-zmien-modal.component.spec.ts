import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZasobZmienModalComponent } from './zasob-zmien-modal.component';

describe('ZasobZmienModalComponent', () => {
  let component: ZasobZmienModalComponent;
  let fixture: ComponentFixture<ZasobZmienModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZasobZmienModalComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ZasobZmienModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
