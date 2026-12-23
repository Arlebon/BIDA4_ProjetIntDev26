import { Component, input } from '@angular/core';
import { DialogModule } from 'primeng/dialog';

@Component({
  imports: [DialogModule],
  selector: 'app-message-dialog',
  styleUrl: './message-dialog.scss',
  templateUrl: './message-dialog.html',
})
export class MessageDialog {
  title = input<string>();
  message = input.required();
}
