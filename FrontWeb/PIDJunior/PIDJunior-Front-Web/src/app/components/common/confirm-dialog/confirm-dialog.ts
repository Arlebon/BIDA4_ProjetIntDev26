import { Component, input, output } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';

@Component({
  imports: [DialogModule, ButtonModule],
  selector: 'app-confirm-dialog',
  styleUrl: './confirm-dialog.scss',
  templateUrl: './confirm-dialog.html',
})
export class ConfirmDialog {
  title = input<string>();
  message = input<string>();
  visible = input.required<boolean>();

  choice = output<boolean>();

  onChoice(value: boolean) {
    this.choice.emit(value);
  }
}
