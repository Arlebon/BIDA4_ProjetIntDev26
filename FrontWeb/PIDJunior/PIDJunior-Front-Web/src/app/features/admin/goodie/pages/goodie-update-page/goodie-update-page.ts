import { Component, inject, OnInit, signal } from '@angular/core';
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
import { ActivatedRoute, Router } from '@angular/router';
import { GoodieDetailsAdmin } from '@models/admin';
import { getImageUrl } from '@core/utils';
import { MessageDialog } from '@components/index';
import { CardModule } from 'primeng/card';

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
    CardModule,
  ],
  selector: 'app-goodie-update-page',
  styleUrl: './goodie-update-page.scss',
  templateUrl: './goodie-update-page.html',
})
export class GoodieUpdatePage implements OnInit {
  private readonly _fb = inject(FormBuilder);
  private readonly _goodieTypeService = inject(GoodieTypeService);
  private readonly _goodieService = inject(GoodieService);
  private readonly _router = inject(Router);
  private readonly _activatedRoute = inject(ActivatedRoute);

  currentGoodieId: number = -1;
  imagePath: string | null = null;

  private _currentGoodie = signal<GoodieDetailsAdmin | null>(null);
  currentGoodie = this._currentGoodie.asReadonly();

  goodieTypes = signal<GoodieTypeList[]>([]);

  name = new FormControl('', [Validators.required, Validators.maxLength(255)]);
  description = new FormControl('', [Validators.required, Validators.maxLength(255)]);
  ean = new FormControl('', [Validators.required, Validators.pattern(/^\d{13}$/)]);
  priceVat = new FormControl<number | null>(null, [Validators.required, Validators.min(0)]);
  quantity = new FormControl<number | null>(null, [Validators.required, Validators.min(0)]);
  discountValue = new FormControl<number | null>(null, [Validators.required, Validators.min(0)]);
  discountValueEnabled = new FormControl(false);
  stockAlert = new FormControl<number | null>(null, [Validators.required, Validators.min(0)]);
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

  dialogTitle = signal<string>('Modification réussie');
  dialogMessage = signal<string>('Le goodie a bien été modifié');
  dialogVisible = signal<boolean>(false);

  constructor() {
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

  ngOnInit(): void {
    this._activatedRoute.params.subscribe({
      next: (params) => {
        this.currentGoodieId = params['id'];
        this._goodieService.getOneAdmin(this.currentGoodieId).subscribe({
          next: (response) => {
            this._currentGoodie.set(response);
          },
          complete: () => {
            this.name.setValue(this.currentGoodie()!.name);
            this.description.setValue(this.currentGoodie()!.description);
            this.ean.setValue(this.currentGoodie()!.ean);
            this.priceVat.setValue(this.currentGoodie()!.priceVAT);
            this.quantity.setValue(this.currentGoodie()!.quantity);
            this.discountValue.setValue(this.currentGoodie()!.discountValue!);
            this.stockAlert.setValue(this.currentGoodie()!.stockAlert!);
            this.releaseDate.setValue(new Date(this.currentGoodie()!.releaseDate));
            this.goodieType.setValue(this.currentGoodie()!.type);
            this.imagePath = getImageUrl(this.currentGoodie()!.imagePath);

            if (this.currentGoodie()!.discountValue) {
              this.discountValue.enable();
              this.discountValueEnabled.setValue(true);
            } else {
              this.discountValue.disable();
              this.discountValueEnabled.setValue(false);
            }

            if (this.currentGoodie()!.stockAlert) {
              this.stockAlert.enable();
              this.stockAlertEnabled.setValue(true);
            } else {
              this.stockAlert.disable();
              this.stockAlertEnabled.setValue(false);
            }
          },
        });
      },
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
        .update(
          {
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
          },
          this.currentGoodieId,
        )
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
