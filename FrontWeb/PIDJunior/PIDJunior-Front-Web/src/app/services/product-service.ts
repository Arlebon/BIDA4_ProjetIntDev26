import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { ProductType } from '@core/enums';
import { environment } from '@env/environment';
import { ProductListAdmin } from '@models/admin';
import { PaginatedList } from '@models/common';

@Service()
export class ProductService {
  private readonly _httpClient = inject(HttpClient);

  getAllAdmin(
    page: number,
    limit: number,
    filterName: string | null,
    filterEan: string | null,
    filterProductType: ProductType | null,
    filterActive: boolean | null,
  ) {
    let params = new HttpParams().set('page', page).set('limit', limit);

    if (filterName) {
      params = params.set('name', filterName);
    }
    if (filterEan) {
      params = params.set('ean', filterEan);
    }
    if (filterProductType) {
      params = params.set('type', filterProductType);
    }
    if (filterActive !== null) {
      params = params.set('active', filterActive);
    }
    return this._httpClient.get<PaginatedList<ProductListAdmin>>(
      environment.apiUrl + 'api/Product/Admin/List-Product',
      {
        params,
      },
    );
  }

  changeStatut(id: number) {
    return this._httpClient.patch<void>(
      environment.apiUrl + `api/Product/Change-Active-Status/${id}`,
      null,
    );
  }
}
