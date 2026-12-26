import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '@env/environment';
import { UserList } from '@models/admin';
import { PaginatedList } from '@models/common';

@Service()
export class UserService {
  private readonly _httpClient = inject(HttpClient);

  getAllAdmin(page: number, limit: number) {
    let params = new HttpParams().set('page', page).set('limit', limit);

    return this._httpClient.get<PaginatedList<UserList>>(
      environment.apiUrl + 'api/User/Admin/List-Users',
      {
        params,
      },
    );
  }

  promote(id: number) {
    return this._httpClient.patch<void>(environment.apiUrl + `api/User/Promote/${id}`, null);
  }
}
