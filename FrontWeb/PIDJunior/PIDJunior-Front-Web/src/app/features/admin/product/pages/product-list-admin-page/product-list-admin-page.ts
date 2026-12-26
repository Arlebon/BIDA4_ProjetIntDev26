import { Component, inject, signal } from '@angular/core';
import { ProductType } from '@core/enums';
import { ProductListAdmin } from '@models/admin';
import { TableList } from '@models/common';
import { ProductService } from '@services/product-service';
import { CardModule } from 'primeng/card';
import { AutoCompleteCompleteEvent, AutoCompleteModule } from 'primeng/autocomplete';
import { ListingTable } from '../../../../../components/common/listing-table/listing-table';
import { TableLazyLoadEvent } from 'primeng/table';
import { getFilterValue } from '@core/utils';
import { FormsModule } from '@angular/forms';
import { Checkbox } from 'primeng/checkbox';
import { ConfirmDialog } from '@components/index';

@Component({
  imports: [CardModule, AutoCompleteModule, FormsModule, ListingTable, Checkbox, ConfirmDialog],
  selector: 'app-product-list-admin-page',
  styleUrl: './product-list-admin-page.scss',
  templateUrl: './product-list-admin-page.html',
})
export class ProductListAdminPage {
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

  productTypes: ProductType[] = Object.values(ProductType);
  selectedProductType: ProductType | null = null;
  filteredProductTypes: ProductType[] = [];

  items = signal<TableList<ProductListAdmin>>({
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
      { field: 'ean', placeholder: 'Rechercher par EAN', type: 'text', matchMode: 'contains' },
    ],
    actions: [{ name: 'changeStatut', label: 'Changer statut' }],
    clickable: true,
    detailsRoute: (row) => this.getProductDetailsRoute(row),
  });

  actions = {
    changeStatut: (id: number) => this.changeStatut(id),
  };

  loadProducts(event: TableLazyLoadEvent) {
    this.lastTableEvent = event;
    const limit = event.rows ?? 20;
    const page = Math.floor((event.first ?? 0) / limit) + 1;
    const filterName = getFilterValue(event.filters, 'name');
    const filterEan = getFilterValue(event.filters, 'ean');

    this._productService
      .getAllAdmin(page, limit, filterName, filterEan, this.selectedProductType, !this.checked)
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

  onFilterProductType(event: AutoCompleteCompleteEvent) {
    let query = event.query.toLowerCase();

    this.filteredProductTypes = this.productTypes.filter((type) =>
      type.toLowerCase().includes(query),
    );
  }

  onProductTypeChange() {
    this.loadProducts({ ...this.lastTableEvent, first: 0 });
  }

  getProductDetailsRoute(row: ProductListAdmin): any[] {
    switch (row.productType) {
      case ProductType.Goodie:
        return ['/admin/goodie/details', row.id];

      case ProductType.Manga:
        return ['/admin/manga/details', row.id];

      default:
        return ['/admin/product'];
    }
  }
  onCheckChange() {
    this.loadProducts(this.lastTableEvent);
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
          this.loadProducts(this.lastTableEvent);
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
