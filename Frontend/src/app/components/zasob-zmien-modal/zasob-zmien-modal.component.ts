import { Component, inject, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';

@Component({
  selector: 'app-zasob-zmien-modal',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './zasob-zmien-modal.component.html',
  styleUrl: './zasob-zmien-modal.component.css'
})
export class ZasobZmienModalComponent {
  modal = inject(NgbActiveModal);
  @Input() ilosc!: number;
}
