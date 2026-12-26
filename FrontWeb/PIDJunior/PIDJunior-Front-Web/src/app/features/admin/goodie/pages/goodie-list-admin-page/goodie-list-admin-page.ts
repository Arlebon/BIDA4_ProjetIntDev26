import { Component, inject, signal } from '@angular/core';
import { TableList } from '@models/common';
import { TableLazyLoadEvent } from 'primeng/table';
import { getFilterValue } from '@core/utils';
import { GoodieService } from '@services/goodie-service';
import { CardModule } from 'primeng/card';
import { CheckboxModule } from 'primeng/checkbox';
import { FormsModule } from '@angular/forms';
import { ButtonDirective } from 'primeng/button';
import { GoodieListAdmin } from '@models/admin';
import { RouterLink } from '@angular/router';
import { ListingTable } from '@components/common/listing-table/listing-table';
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
  selector: 'app-goodie-list-admin-page',
  styleUrl: './goodie-list-admin-page.scss',
  templateUrl: './goodie-list-admin-page.html',
})
export class GoodieListAdminPage {
  private readonly _goodieService = inject(GoodieService);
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

  items = signal<TableList<GoodieListAdmin>>({
    elements: [],
    totalItems: 0,
    columns: [
      { field: 'name', header: 'Nom' },
      { field: 'ean', header: 'EAN' },
      { field: 'priceVAT', header: 'Prix TTC', pipe: 'currency' },
      { field: 'quantity', header: 'Quantité' },
      { field: 'discountValue', header: 'Promotion', pipe: 'percent' },
    ],
    filters: [
      { field: 'name', placeholder: 'Rechercher par nom', type: 'text', matchMode: 'contains' },
      { field: 'ean', placeholder: 'Rechercher par code EAN', type: 'text', matchMode: 'contains' },
    ],
    actions: [{ name: 'changeStatut', label: 'Changer statut' }],
    clickable: true,
    detailsRoute: (row) => ['/admin/goodie/details', row.id],
  });

  actions = {
    changeStatut: (id: number) => this.changeStatut(id),
  };

  loadGoodies(event: TableLazyLoadEvent) {
    this.lastTableEvent = event;
    const limit = event.rows ?? 20;
    const page = Math.floor((event.first ?? 0) / limit) + 1;
    const filterName = getFilterValue(event.filters, 'name');
    const filterEan = getFilterValue(event.filters, 'ean');

    this._goodieService.getAllAdmin(page, limit, filterName, filterEan, !this.checked).subscribe({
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
    this.loadGoodies(this.lastTableEvent);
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
          this.loadGoodies(this.lastTableEvent);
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
