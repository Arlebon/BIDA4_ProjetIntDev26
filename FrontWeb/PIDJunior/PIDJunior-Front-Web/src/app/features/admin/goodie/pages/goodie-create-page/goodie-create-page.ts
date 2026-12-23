import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { FloatLabelModule } from 'primeng/floatlabel';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { CheckboxModule } from 'primeng/checkbox';
import { DatePickerModule } from 'primeng/datepicker';
import { FileSelectEvent, FileUploadModule } from 'primeng/fileupload';
import { AutoCompleteCompleteEvent, AutoCompleteModule } from 'primeng/autocomplete';
import { GoodieTypeService } from '@services/goodie-type-service';
import { GoodieTypeList } from '@models/goodie-type';
import { GoodieService } from '@services/goodie-service';
import { Router } from '@angular/router';
import { MessageDialog } from '@components/index';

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
    FileUploadModule,
    MessageDialog,
  ],
  selector: 'app-goodie-create-page',
  styleUrl: './goodie-create-page.scss',
  templateUrl: './goodie-create-page.html',
})
export class GoodieCreatePage {
  private readonly _fb = inject(FormBuilder);
  private readonly _goodieTypeService = inject(GoodieTypeService);
  private readonly _goodieService = inject(GoodieService);
  private readonly _router = inject(Router);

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
  goodieType = new FormControl<GoodieTypeList | null>(null, [Validators.required]);
  image = new FormControl<File | null>(null);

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
    image: this.image,
  });

  dialogTitle = signal<string>('Ajout réussi');
  dialogMessage = signal<string>('Le goodie a bien été ajouté');
  dialogVisible = signal<boolean>(false);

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

  onImageSelect(event: FileSelectEvent) {
    this.image.setValue(event.files[0]);
    console.log(this.goodieForm);
    this.image.markAsTouched();
  }

  formatDateOnly(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  async onSubmit() {
    if (this.goodieForm.valid) {
      this._goodieService
        .create({
          name: this.goodieForm.value.name!,
          description: this.goodieForm.value.description!,
          ean: this.goodieForm.value.ean!,
          priceVat: this.goodieForm.value.priceVat!,
          quantity: this.goodieForm.value.quantity!,
          discountValue: this.goodieForm.value.discountValue ?? null,
          stockAlert: this.goodieForm.value.stockAlert ?? null,
          releaseDate: this.formatDateOnly(this.goodieForm.value.releaseDate!),
          idType: this.goodieForm.value.goodieType!.id,
          image: this.goodieForm.value.image ?? null,
        })
        .subscribe({
          next: () => {
            this.dialogVisible.set(true);
          },
        });
    }
  }

  onDialogClose() {
    this.dialogVisible.set(false);
    this._router.navigate(['/admin/goodie']);
  }
}
