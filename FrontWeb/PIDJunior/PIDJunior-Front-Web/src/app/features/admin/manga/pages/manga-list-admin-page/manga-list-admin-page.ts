import { Component, inject, signal } from '@angular/core';
import { ListingTable } from '../../../../../components/common/listing-table/listing-table';
import { CardModule } from 'primeng/card';
import { CheckboxModule } from 'primeng/checkbox';
import { FormsModule } from '@angular/forms';
import { ButtonDirective } from 'primeng/button';
import { MangaService } from '@services/manga-service';
import { TableLazyLoadEvent } from 'primeng/table';
import { TableList } from '@models/common';
import { getFilterValue } from '@core/utils';
import { MangaListAdmin } from '@models/admin/manga/manga-list-admin-model';
import { RouterLink } from '@angular/router';
import { ProductService } from '@services/product-service';
import { ConfirmDialog } from '@components/index';

@Component({
  imports: [
    ListingTable,
    CardModule,
    CheckboxModule,
    FormsModule,
    ButtonDirective,
    RouterLink,
    ConfirmDialog,
  ],
  selector: 'app-manga-list-admin-page',
  styleUrl: './manga-list-admin-page.scss',
  templateUrl: './manga-list-admin-page.html',
})
export class MangaListAdminPage {
  private readonly _mangaService = inject(MangaService);
  private readonly _productService = inject(ProductService);

  private pendingAction: (() => void) | null = null;

  confirmDialogTitle = signal<string>('');
  confirmDialogMessage = signal<string>('');
  confirmDialogVisible = signal<boolean>(false);

  private lastTableEvent: TableLazyLoadEvent = {
    first: 0,
    rows: 20,
  };
  checked: boolean = false;

  items = signal<TableList<MangaListAdmin>>({
    elements: [],
    totalItems: 0,
    columns: [
      { field: 'name', header: 'Nom' },
      { field: 'isbn', header: 'ISBN' },
      { field: 'author', header: 'Auteur' },
      { field: 'genre', header: 'Genre' },
      { field: 'priceVAT', header: 'Prix TTC', pipe: 'currency' },
      { field: 'quantity', header: 'Quantité' },
      { field: 'discountValue', header: 'Promotion', pipe: 'percent' },
    ],
    filters: [
      { field: 'name', placeholder: 'Rechercher par nom', type: 'text', matchMode: 'contains' },
      {
        field: 'isbn',
        placeholder: 'Rechercher par code ISBN',
        type: 'text',
        matchMode: 'contains',
      },
      {
        field: 'author',
        placeholder: 'Rechercher par nom d auteur',
        type: 'text',
        matchMode: 'contains',
      },
      { field: 'genre', placeholder: 'Rechercher par genre', type: 'text', matchMode: 'contains' },
    ],
    actions: [{ name: 'changeStatut', label: 'Changer statut' }],
    clickable: true,
    detailsRoute: (row) => ['/admin/manga/details', row.id],
  });
  actions = {
    changeStatut: (id: number) => this.changeStatut(id),
  };

  loadMangas(event: TableLazyLoadEvent) {
    this.lastTableEvent = event;
    const limit = event.rows ?? 20;
    const page = Math.floor((event.first ?? 0) / limit) + 1;
    const filterName = getFilterValue(event.filters, 'name');
    const filterIsbn = getFilterValue(event.filters, 'isbn');
    const filterAuthor = getFilterValue(event.filters, 'author');
    const filterGenre = getFilterValue(event.filters, 'genre');
    this._mangaService
      .getAllAdmin(page, limit, filterName, filterIsbn, filterAuthor, filterGenre, !this.checked)
      .subscribe({
        next: (response) => {
          this.items.set({
            ...this.items(),
            elements: response.items.map((manga) => ({
              ...manga,
              author: manga.authors.map((author) => author.name).join(', '),
              genre: manga.genres.map((genre) => genre.name).join(', '),
            })),
            totalItems: response.totalItems,
          });
        },
      });
  }
  onCheckChange() {
    this.loadMangas(this.lastTableEvent);
  }
  onClickAction(id: number, actionName: any) {
    this.actions[actionName as keyof typeof this.actions](id);
  }

  changeStatut(id: number) {
    this.confirmDialogTitle.set('Confirmation');
    this.confirmDialogMessage.set('Êtes-vous sûr de vouloir changer de statut ?');
    this.confirmDialogVisible.set(true);

    this.pendingAction = () =>
      this._productService.changeStatut(id).subscribe({
        next: () => {
          this.loadMangas(this.lastTableEvent);
        },
      });
  }

  onConfirmDialogChoice(choice: boolean) {
    this.confirmDialogVisible.set(false);

    const action = this.pendingAction;
    this.pendingAction = null;

    if (choice && action !== null) {
      action();
    }
  }
}
