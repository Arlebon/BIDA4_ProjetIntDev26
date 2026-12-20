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

@Component({
  imports: [ListingTable, CardModule, CheckboxModule, FormsModule, ButtonDirective],
  selector: 'app-manga-list-admin-page',
  styleUrl: './manga-list-admin-page.scss',
  templateUrl: './manga-list-admin-page.html',
})
export class MangaListAdminPage {
  private readonly _mangaService = inject(MangaService);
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
      { field: 'author', header: 'auteur' },
      { field: 'genre', header: 'genre' },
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
    actions: [{ name: 'test', label: 'TEST' }],
    clickable: true,
    detailsRoute: (row) => ['/admin/manga/details', row.id],
  });
  actions = {
    test: this.test,
  };

  loadMangas(event: TableLazyLoadEvent) {
    this.lastTableEvent = event;
    const limit = event.rows ?? 20;
    const page = Math.floor((event.first ?? 0) / limit) + 1;
    const filterName = getFilterValue(event.filters, 'name');
    const filterIsbn = getFilterValue(event.filters, 'isbn');
    const filterAuthor = getFilterValue(event.filters, 'author');
    const filterGenre = getFilterValue(event.filters, 'genre');
    console.log(filterGenre , filterIsbn , filterAuthor , filterName);
    this._mangaService
      .getAllAdmin(page, limit, filterName, filterIsbn, filterAuthor, filterGenre)
      .subscribe({
        next: (response) => {
          this.items.set({
            ...this.items(),
            elements: response.items,
            totalItems: response.totalItems,
          });
        },
      });
  }
  onCheckChange() {
    if (this.checked) {
      this.items.set({
        ...this.items(),
        elements: [],
        totalItems: 0,
      });
      console.log('Checked');
    } else {
      this.loadMangas(this.lastTableEvent);
      console.log('Unchecked');
    }
  }
  onClickAction(id: number, actionName: any) {
    this.actions[actionName as keyof typeof this.actions](id);
  }

  test(id: number) {
    console.log(`GG ${id}`);
  }
}
