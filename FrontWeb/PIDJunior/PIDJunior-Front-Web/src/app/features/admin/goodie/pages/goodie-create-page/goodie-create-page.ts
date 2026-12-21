import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { FloatLabelModule } from 'primeng/floatlabel';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { CheckboxModule } from 'primeng/checkbox';
import { DatePickerModule } from 'primeng/datepicker';
import { AutoCompleteCompleteEvent, AutoCompleteModule } from 'primeng/autocomplete';
import { GoodieTypeService } from '@services/goodie-type-service';
import { GoodieTypeList } from '@models/goodie-type';

@Component({
  imports: [
    ReactiveFormsModule,
    FloatLabelModule,
    InputTextModule,
    InputNumberModule,
    ButtonModule,
    CheckboxModule,
    DatePickerModule,
    AutoCompleteModule,
  ],
  selector: 'app-goodie-create-page',
  styleUrl: './goodie-create-page.scss',
  templateUrl: './goodie-create-page.html',
})
export class GoodieCreatePage {
  private readonly _fb = inject(FormBuilder);
  private readonly _goodieTypeService = inject(GoodieTypeService);

  goodieTypes = signal<GoodieTypeList[]>([]);

  name = new FormControl('', [Validators.required, Validators.maxLength(255)]);
  description = new FormControl('', [Validators.required, Validators.maxLength(255)]);
  ean = new FormControl('', [Validators.required, Validators.pattern(/^\d{13}$/)]);
  priceVat = new FormControl(null, [Validators.required, Validators.min(0)]);
  quantity = new FormControl(null, [Validators.required, Validators.min(0)]);
  discountValue = new FormControl(null, [Validators.required, Validators.min(0)]);
  discountValueEnabled = new FormControl(false);
  stockAlert = new FormControl(null, [Validators.required, Validators.min(0)]);
  stockAlertEnabled = new FormControl(false);
  releaseDate = new FormControl(new Date(), [Validators.required]);
  goodieType = new FormControl(null, [Validators.required]);

  goodieForm = this._fb.group({
    name: this.name,
    description: this.description,
    ean: this.ean,
    priceVat: this.priceVat,
    quantity: this.quantity,
    discountValue: this.discountValue,
    stockAlert: this.stockAlert,
    releaseDate: this.releaseDate,
    goodieType: this.goodieType,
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

  onFilterGoodieType(event: AutoCompleteCompleteEvent) {
    if (event.query) {
      this._goodieTypeService.getAll(event.query.toLowerCase()).subscribe({
        next: (response) => {
          this.goodieTypes.set(response);
        },
      });
    } else {
      this._goodieTypeService.getAll(null).subscribe({
        next: (response) => {
          this.goodieTypes.set(response);
        },
      });
    }
  }
}
