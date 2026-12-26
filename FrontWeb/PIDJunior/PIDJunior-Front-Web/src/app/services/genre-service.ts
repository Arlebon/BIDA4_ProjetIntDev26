import { inject, Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '@env/environment';
import { GenreAdminDetails } from '@models/admin';

@Service()
export class GenreService {

  private readonly _httpClient = inject(HttpClient);

  getAll(filter: string | null) {
    let params = new HttpParams();

    if (filter) {
      params = params.set('filter', filter);
    }

    return this._httpClient.get<GenreAdminDetails[]>(environment.apiUrl + 'api/Genre/List-Genres', {
      params,
    });
  }
}
