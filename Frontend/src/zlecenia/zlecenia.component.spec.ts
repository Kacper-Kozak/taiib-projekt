import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZleceniaComponent } from './zlecenia.component';

describe('ZleceniaComponent', () => {
  let component: ZleceniaComponent;
  let fixture: ComponentFixture<ZleceniaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZleceniaComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ZleceniaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
