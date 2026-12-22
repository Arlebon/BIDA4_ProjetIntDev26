import { inject ,Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MangaListAdmin } from '@models/admin/manga/manga-list-admin-model';
import { PaginatedList } from '@models/common';
import { environment } from '@env/environment';
import { GoodieDetailsAdmin, MangaDetailsAdminModel } from '@models/admin';
import { MangaDetailsAdminPage } from '../features/admin/manga/pages/manga-details-admin-page/manga-details-admin-page';
import { CarrouselMangaItem } from '@models/manga';


@Service()
export class MangaService{
  private readonly _httpClient =inject(HttpClient);

  getAllAdmin(page: number, limit: number, filterName: string | null, filterIsbn: string | null,
              filterAuthor:string | null , filterGenre:string | null, filterActive: boolean | null){

    let params = new HttpParams().set('page', page).set('limit', limit);

    if (filterName) {
      params = params.set('name', filterName);
    }
    if (filterIsbn) {
      params = params.set('ISBN', filterIsbn);
    }
    if(filterAuthor){
      params = params.set('author' , filterAuthor);
    }
    if(filterGenre){
      params = params.set('genre' , filterGenre);
    }
    if(filterActive !==null){
      params = params.set('active' , filterActive);
    }
    return this._httpClient.get<PaginatedList<MangaListAdmin>>(
      environment.apiUrl + 'api/Manga/Admin/List-Mangas',
      {
        params,
      },
    );
  }
  getOneAdmin(id: number) {
    return this._httpClient.get<MangaDetailsAdminModel>(
      environment.apiUrl + `api/Manga/Admin/Details/${id}`,
    );
  }


  getCarrouselItem() {
    return this._httpClient.get<CarrouselMangaItem[]>(
      environment.apiUrl + `api/Manga/Carrousel`,
    );
  }
}
