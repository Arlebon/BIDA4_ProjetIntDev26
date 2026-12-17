import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '@env/environment';
import { GoodieListAdmin } from '@models/admin';
import { PaginatedList } from '@models/common';

@Service()
export class GoodieService {
  private readonly _httpClient = inject(HttpClient);

  getAll(page: number, limit: number, filterName: string, filterEan: string) {
    return this._httpClient.get<PaginatedList<GoodieListAdmin>>(
      environment.apiUrl + 'api/Goodie/List-Goodies-Admin',
      {
        params: { page, limit, name: filterName, ean: filterEan },
      },
    );
  }
}
