import { inject, Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '@env/environment';
import { SeriesAdminDetails } from '@models/admin';

@Service()
export class SeriesService {

  private readonly _httpClient = inject(HttpClient);

  getAll(filter: string | null) {
    let params = new HttpParams();

    if (filter) {
      params = params.set('filter', filter);
    }

    return this._httpClient.get<SeriesAdminDetails[]>(
      environment.apiUrl + 'api/Series/List-Series',
      {
        params,
      },
    );
  }
}
