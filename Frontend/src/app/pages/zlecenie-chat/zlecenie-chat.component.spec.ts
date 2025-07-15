import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZlecenieChatComponent } from './zlecenie-chat.component';

describe('ZlecenieChatComponent', () => {
  let component: ZlecenieChatComponent;
  let fixture: ComponentFixture<ZlecenieChatComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZlecenieChatComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ZlecenieChatComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
