import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '@env/environment';
import { GoodieDetailsAdmin, GoodieListAdmin } from '@models/admin';
import { PaginatedList } from '@models/common';

@Service()
export class GoodieService {
  private readonly _httpClient = inject(HttpClient);

  getAllAdmin(page: number, limit: number, filterName: string, filterEan: string) {
    return this._httpClient.get<PaginatedList<GoodieListAdmin>>(
      environment.apiUrl + 'api/Goodie/Admin/List-Goodies',
      {
        params: { page, limit, name: filterName, ean: filterEan },
      },
    );
  }

  getOneAdmin(id: number) {
    return this._httpClient.get<GoodieDetailsAdmin>(
      environment.apiUrl + `api/Goodie/Admin/Details/${id}`,
    );
  }
}
