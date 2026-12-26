import { inject, Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '@env/environment';
import { AuthorAdminDetails } from '@models/admin';

@Service()
export class AuthorService {

  private readonly _httpClient = inject(HttpClient);

  getAll(filter: string | null) {
    let params = new HttpParams();

    if (filter) {
      params = params.set('filter', filter);
    }
    return this._httpClient.get<AuthorAdminDetails[]>(environment.apiUrl + 'api/Author/List-Author', {
      params,
    });
  }
}
