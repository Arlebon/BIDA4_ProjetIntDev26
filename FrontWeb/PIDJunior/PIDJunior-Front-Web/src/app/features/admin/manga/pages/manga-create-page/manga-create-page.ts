import { Component, inject, signal } from '@angular/core';
import { AutoComplete, AutoCompleteCompleteEvent } from 'primeng/autocomplete';
import { ButtonDirective } from 'primeng/button';
import { Checkbox } from 'primeng/checkbox';
import { DatePicker } from 'primeng/datepicker';
import { FileSelectEvent, FileUpload } from 'primeng/fileupload';
import { FloatLabel } from 'primeng/floatlabel';
import { InputNumber } from 'primeng/inputnumber';
import { InputText } from 'primeng/inputtext';
import { MessageDialog } from '@components/common/message-dialog/message-dialog';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MangaService } from '@services/manga-service';
import { GenreService } from '@services/genre-service';
import { AuthorService } from '@services/author-service';
import { SeriesService } from '@services/series-service';
import { GenreAdminDetails } from '@models/admin/manga/genre';
import { AuthorAdminDetails } from '@models/admin/manga/author';
import { SeriesAdminDetails } from '@models/admin/manga/series';


@Component({
  imports: [
    AutoComplete,
    ButtonDirective,
    Checkbox,
    DatePicker,
    FileUpload,
    FloatLabel,
    InputNumber,
    InputText,
    MessageDialog,
    ReactiveFormsModule,
  ],
  selector: 'app-manga-create-page',
  styleUrl: './manga-create-page.scss',
  templateUrl: './manga-create-page.html',
})
export class MangaCreatePage {
  private readonly _router = inject(Router);
  private readonly _fb = inject(FormBuilder);
  private readonly _mangaService = inject(MangaService);
  private readonly _authorService = inject(AuthorService);
  private readonly _genreService = inject(GenreService);
  private readonly _seriesService = inject(SeriesService);
  private objectUrl : string |null = null;

  previewImage = signal<string | null>(null);
  seriesChoice = signal<SeriesAdminDetails[]>([]);
  authorList = signal<AuthorAdminDetails[]>([]);
  genreList = signal<GenreAdminDetails[]>([]);

  series = new FormControl<SeriesAdminDetails | null>(null, [Validators.required]);
  summary = new FormControl('', [Validators.required, Validators.maxLength(255)]);
  isbn = new FormControl('', [Validators.required, Validators.pattern(/^\d{13}$/)]);
  priceVat = new FormControl(null, [Validators.required, Validators.min(0)]);
  quantity = new FormControl(null, [Validators.required, Validators.min(0)]);
  volume = new FormControl(null, [Validators.required, Validators.min(0)]);
  discountValue = new FormControl(null, [Validators.required, Validators.min(0)]);
  discountValueEnabled = new FormControl(false);
  stockAlert = new FormControl(null, [Validators.required, Validators.min(0)]);
  stockAlertEnabled = new FormControl(false);
  releaseDate = new FormControl(new Date(), [Validators.required]);
  genreInput = new FormControl<GenreAdminDetails | null>(null);
  authorInput = new FormControl<AuthorAdminDetails | null>(null);
  genresList = new FormControl<GenreAdminDetails[]>([], {
    nonNullable: true,
    validators: [Validators.required],
  });
  authorsList = new FormControl<AuthorAdminDetails[]>([], {
    nonNullable: true,
    validators: [Validators.required],
  });
  image = new FormControl<File | null>(null);

  mangaForm = this._fb.group({
    series: this.series,
    summary: this.summary,
    isbn: this.isbn,
    priceVat: this.priceVat,
    quantity: this.quantity,
    volume: this.volume,
    discountValue: this.discountValue,
    stockAlert: this.stockAlert,
    releaseDate: this.releaseDate,
    genres: this.genresList,
    authors: this.authorsList,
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

    this.isbn.valueChanges.subscribe((isbn) => {
      if (isbn && /^\d{13}$/.test(isbn)) {
        this.checkOpenLibraryCover(isbn);
      } else if (!this.image.value) {
        this.previewImage.set(null);
      }
    });
  }
  formatDateOnly(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }
  async onSubmit() {
    if (this.mangaForm.valid) {
      this._mangaService
        .create({
          series: this.mangaForm.value.series!,
          summary: this.mangaForm.value.summary!,
          isbn: this.mangaForm.value.isbn!,
          priceVat: this.mangaForm.value.priceVat!,
          quantity: this.mangaForm.value.quantity!,
          volume: this.mangaForm.value.volume!,
          discountValue: this.mangaForm.value.discountValue ?? null,
          stockAlert: this.mangaForm.value.stockAlert ?? null,
          releaseDate: this.formatDateOnly(this.mangaForm.value.releaseDate!),
          genres: this.mangaForm.value.genres!,
          authors: this.mangaForm.value.authors!,
          image: this.mangaForm.value.image ?? null,
        })
        .subscribe({
          next: () => {
            this.dialogVisible.set(true);
          },
        });
    }
  }

  protected SerieFilter(event: AutoCompleteCompleteEvent): void {
    if (event.query) {
      this._seriesService.getAll(event.query.toLowerCase()).subscribe({
        next: (response) => {
          this.seriesChoice.set(response);
        },
      });
    } else {
      this._seriesService.getAll(null).subscribe({
        next: (response) => {
          this.seriesChoice.set(response);
        },
      });
    }
  }

  protected onEnterSeries(event : Event): void{
    event.preventDefault();

    const input = event.target as HTMLInputElement;
    const name = input.value.trim();

    if(!name) return;

    this.series.setValue({
      id:0,
      name: name
    });

    this.series.markAsTouched();
  }

  protected onFilterGenre(event: AutoCompleteCompleteEvent): void {
    if (event.query) {
      this._genreService.getAll(event.query.toLowerCase()).subscribe({
        next: (response) => {
          this.genreList.set(response);
        },
      });
    } else {
      this._genreService.getAll(null).subscribe({
        next: (response) => {
          this.genreList.set(response);
        },
      });
    }
  }

  protected onSelectedGenre(value: GenreAdminDetails): void {
    if (!value) return;

    const exists = this.genresList.value.some(
      (genre) => genre.id === value.id || genre.name.toLowerCase() === value.name.toLowerCase(),
    );

    if (!exists) {
      this.genresList.setValue([...this.genresList.value, value]);
    }

    this.genreInput.reset();
  }

  protected onEnterGenre(event: Event): void {
    event.preventDefault();
    const input = event.target as HTMLInputElement;
    const name = input.value.trim();
    if (!name) return;
    const exists = this.genresList.value.some(
      (genre) => genre.name.toLowerCase() === name.toLowerCase(),
    );
    if (!exists) {
      this.genresList.setValue([...this.genresList.value, { id: 0, name }]);
    }

    this.genreInput.reset();
  }

  protected removeGenre(genre: GenreAdminDetails): void {
    this.genresList.setValue(
      this.genresList.value.filter((item) => item.id !== genre.id || item.name !== genre.name),
    );
  }

  protected onFilterAuthors(event: AutoCompleteCompleteEvent): void {
    if (event.query) {
      this._authorService.getAll(event.query.toLowerCase()).subscribe({
        next: (response) => {
          this.authorList.set(response);
        },
      });
    } else {
      this._authorService.getAll(null).subscribe({
        next: (response) => {
          this.authorList.set(response);
        },
      });
    }
  }

  protected onSelectAuthor(value: AuthorAdminDetails): void {
    if (!value) return;

    const exists = this.authorsList.value.some(
      (author) => author.id === value.id || author.name.toLowerCase() === value.name.toLowerCase(),
    );

    if (!exists) {
      this.authorsList.setValue([...this.authorsList.value, value]);
    }

    this.authorInput.reset();
  }

  protected onEnterAuthor(event: Event): void {
    event.preventDefault();

    const input = event.target as HTMLInputElement;
    const name = input.value.trim();

    if (!name) return;

    const exists = this.authorsList.value.some(
      (author) => author.name.toLowerCase() === name.toLowerCase(),
    );

    if (!exists) {
      this.authorsList.setValue([...this.authorsList.value, { id: 0, name }]);
    }

    this.authorInput.reset();
  }

  protected removeAuthor(author: AuthorAdminDetails): void {
    this.authorsList.setValue(
      this.authorsList.value.filter((item) => item.id !== author.id || item.name !== author.name),
    );
  }

  protected onImageSelect(event: FileSelectEvent): void {
    const file = event.files[0];

    if (!file) return;

    this.image.setValue(file);
    this.image.markAsTouched();

    if (this.objectUrl) {
      URL.revokeObjectURL(this.objectUrl);
    }

    this.objectUrl = URL.createObjectURL(file);
    this.previewImage.set(this.objectUrl);
  }
  protected onImageClear(): void {
    this.image.setValue(null);

    if (this.objectUrl) {
      URL.revokeObjectURL(this.objectUrl);
      this.objectUrl = null;
    }

    const isbn = this.isbn.value;

    if (isbn && /^\d{13}$/.test(isbn)) {
      this.checkOpenLibraryCover(isbn);
    } else {
      this.previewImage.set(null);
    }
  }

  protected onDialogClose() {
    this.dialogVisible.set(false);
    this._router.navigate(['/admin/manga']);
  }

  private checkOpenLibraryCover(isbn: string): void {
    const url = `https://covers.openlibrary.org/b/isbn/${isbn}-L.jpg?default=false`;

    const img = new Image();

    img.onload = () => {
      if (!this.image.value) {
        this.previewImage.set(url);
      }
    };

    img.onerror = () => {
      if (!this.image.value) {
        this.previewImage.set(null);
      }
    };

    img.src = url;
  }
}

