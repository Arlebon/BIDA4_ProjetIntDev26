import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '@env/environment';
import { GoodieCreate, GoodieDetailsAdmin, GoodieListAdmin, GoodieUpdate } from '@models/admin';
import { PaginatedList } from '@models/common';
import { CarrouselGoodieItem } from '@models/goodie';

@Service()
export class GoodieService {
  private readonly _httpClient = inject(HttpClient);

  getAllAdmin(
    page: number,
    limit: number,
    filterName: string | null,
    filterEan: string | null,
    filterActive: boolean | null,
  ) {
    let params = new HttpParams().set('page', page).set('limit', limit);

    if (filterName) {
      params = params.set('name', filterName);
    }
    if (filterEan) {
      params = params.set('ean', filterEan);
    }
    if (filterActive !== null) {
      params = params.set('active', filterActive);
    }
    return this._httpClient.get<PaginatedList<GoodieListAdmin>>(
      environment.apiUrl + 'api/Goodie/Admin/List-Goodies',
      {
        params,
      },
    );
  }

  getOneAdmin(id: number) {
    return this._httpClient.get<GoodieDetailsAdmin>(
      environment.apiUrl + `api/Goodie/Admin/Details/${id}`,
    );
  }

  create(goodie: GoodieCreate) {
    const formData: FormData = new FormData();

    formData.append('Name', goodie.name);
    formData.append('Description', goodie.description);
    formData.append('EAN', goodie.ean);
    formData.append('PriceVAT', String(goodie.priceVat));
    formData.append('Quantity', String(goodie.quantity));

    if (goodie.stockAlert !== null) {
      formData.append('StockAlert', String(goodie.stockAlert));
    }

    if (goodie.discountValue) {
      formData.append('DiscountValue', String(goodie.discountValue));
    }

    if (goodie.image) {
      formData.append('Image', goodie.image);
    }

    formData.append('IdType', String(goodie.idType));
    formData.append('ReleaseDate', goodie.releaseDate);

    return this._httpClient.post<GoodieCreate>(environment.apiUrl + 'api/Goodie/Add', formData);
  }
  getCarrouselitem() {
    return this._httpClient.get<CarrouselGoodieItem[]>(environment.apiUrl + `api/Goodie/Carrousel`);
  }

  update(goodie: GoodieUpdate, id: number) {
    const formData: FormData = new FormData();

    formData.append('Name', goodie.name);
    formData.append('Description', goodie.description);
    formData.append('EAN', goodie.ean);
    formData.append('PriceVAT', String(goodie.priceVat));
    formData.append('Quantity', String(goodie.quantity));

    if (goodie.stockAlert !== null) {
      formData.append('StockAlert', String(goodie.stockAlert));
    }

    if (goodie.discountValue) {
      formData.append('DiscountValue', String(goodie.discountValue));
    }

    if (goodie.image) {
      formData.append('Image', goodie.image);
    }

    formData.append('IdType', String(goodie.idType));
    formData.append('ReleaseDate', goodie.releaseDate);

    return this._httpClient.patch<GoodieCreate>(
      environment.apiUrl + 'api/Goodie/Update/' + id,
      formData,
    );
  }
}
