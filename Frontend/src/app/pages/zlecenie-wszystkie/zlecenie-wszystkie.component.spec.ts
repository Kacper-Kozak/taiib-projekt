import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZlecenieWszystkieComponent } from './zlecenie-wszystkie.component';

describe('ZlecenieWszystkieComponent', () => {
  let component: ZlecenieWszystkieComponent;
  let fixture: ComponentFixture<ZlecenieWszystkieComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZlecenieWszystkieComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ZlecenieWszystkieComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
