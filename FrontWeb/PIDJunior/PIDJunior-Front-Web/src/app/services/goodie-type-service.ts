import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '@env/environment';
import { GoodieTypeList } from '@models/goodie-type';

@Service()
export class GoodieTypeService {
  private readonly _httpClient = inject(HttpClient);

  getAll(filter: string | null) {
    let params = new HttpParams();

    if (filter) {
      params = params.set('filter', filter);
    }

    return this._httpClient.get<GoodieTypeList[]>(
      environment.apiUrl + 'api/GoodieType/List-Goodie-Type',
      {
        params,
      },
    );
  }
}
