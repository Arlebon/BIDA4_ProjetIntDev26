import { Component, inject } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { FloatLabelModule } from 'primeng/floatlabel';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { CheckboxModule } from 'primeng/checkbox';

@Component({
  imports: [
    ReactiveFormsModule,
    FloatLabelModule,
    InputTextModule,
    InputNumberModule,
    ButtonModule,
    CheckboxModule,
  ],
  selector: 'app-goodie-create-page',
  styleUrl: './goodie-create-page.scss',
  templateUrl: './goodie-create-page.html',
})
export class GoodieCreatePage {
  private readonly _fb = inject(FormBuilder);

  name = new FormControl('', [Validators.required, Validators.maxLength(255)]);
  description = new FormControl('', [Validators.required, Validators.maxLength(255)]);
  ean = new FormControl('', [Validators.required, Validators.pattern(/^\d{13}$/)]);
  priceVat = new FormControl(null, [Validators.required, Validators.min(0)]);
  quantity = new FormControl(null, [Validators.required, Validators.min(0)]);
  discountValue = new FormControl(null, [Validators.required, Validators.min(0)]);
  discountValueEnabled = new FormControl(false);
  stockAlert = new FormControl(null, [Validators.required, Validators.min(0)]);
  stockAlertEnabled = new FormControl(false);

  goodieForm = this._fb.group({
    name: this.name,
    description: this.description,
    ean: this.ean,
    priceVat: this.priceVat,
    quantity: this.quantity,
  });

  constructor() {
    this.discountValue.disable();
    this.stockAlert.disable();

    this.discountValueEnabled.valueChanges.subscribe((enabled) => {
      if (enabled) {
        this.discountValue.enable();
      } else {
        this.discountValue.disable();
      }
    });

    this.stockAlertEnabled.valueChanges.subscribe((enabled) => {
      if (enabled) {
        this.stockAlert.enable();
      } else {
        this.stockAlert.disable();
      }
    });
  }
}
