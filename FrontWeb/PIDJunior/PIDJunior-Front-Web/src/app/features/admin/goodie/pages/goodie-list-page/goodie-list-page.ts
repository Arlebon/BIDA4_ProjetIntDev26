import { Component, inject, signal } from '@angular/core';
import { ListingTable } from '../../../../../components/common/listing-table/listing-table';
import { TableList } from '@models/common';
import { TableLazyLoadEvent } from 'primeng/table';
import { getFilterValue } from '@core/utils';
import { GoodieService } from '@services/goodie-service';

@Component({
  imports: [ListingTable],
  selector: 'app-goodie-list-page',
  styleUrl: './goodie-list-page.scss',
  templateUrl: './goodie-list-page.html',
})
export class GoodieListPage {
  private readonly _goodieService = inject(GoodieService);

  items = signal<TableList>({
    elements: [],
    totalItems: 0,
    columns: [
      { field: 'name', header: 'Nom' },
      { field: 'ean', header: 'EAN' },
      { field: 'priceVAT', header: 'Prix TTC', pipe: 'currency' },
      { field: 'quantity', header: 'Quantité' },
    ],
    filters: [
      { field: 'name', placeholder: 'Rechercher par nom', type: 'text', matchMode: 'contains' },
      { field: 'ean', placeholder: 'Rechercher par code EAN', type: 'text', matchMode: 'contains' },
    ],
    actions: [{ name: 'test', label: 'TEST' }],
    clickable: true,
  });

  actions = {
    test: this.test,
  };

  loadGoodies(event: TableLazyLoadEvent) {
    const limit = event.rows ?? 20;
    const page = Math.floor((event.first ?? 0) / limit) + 1;
    const filterName = getFilterValue(event.filters, 'name');
    const filterEan = getFilterValue(event.filters, 'ean');

    this._goodieService.getAll(page, limit, filterName, filterEan).subscribe({
      next: (response) => {
        this.items.set({
          ...this.items(),
          elements: response.items,
          totalItems: response.totalItems,
        });
      },
    });
  }

  onClickAction(id: number, actionName: string) {
    const action = this.actions[actionName as keyof typeof this.actions];
    action(id);
  }

  test(id: number) {
    console.log(`GG ${id}`);
  }
}
