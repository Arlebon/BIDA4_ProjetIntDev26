import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '@env/environment';
import { GoodieDetailsAdmin, GoodieListAdmin } from '@models/admin';
import { PaginatedList } from '@models/common';

@Service()
export class GoodieService {
  private readonly _httpClient = inject(HttpClient);

  getAllAdmin(page: number, limit: number, filterName: string | null, filterEan: string | null, filterActive: boolean | null) {
    let params = new HttpParams().set('page', page).set('limit', limit);

    if (filterName) {
      params = params.set('name', filterName);
    }
    if (filterEan) {
      params = params.set('ean', filterEan);
    }
    if(filterActive !==null){
      params = params.set('active',filterActive);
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
}
