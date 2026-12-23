import { Component, input, output } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';

@Component({
  imports: [DialogModule, ButtonModule],
  selector: 'app-message-dialog',
  styleUrl: './message-dialog.scss',
  templateUrl: './message-dialog.html',
})
export class MessageDialog {
  title = input<string>();
  message = input<string>();
  visible = input.required<boolean>();

  close = output<void>();

  onClose() {
    this.close.emit();
  }
}
