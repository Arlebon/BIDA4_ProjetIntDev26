import { inject ,Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MangaListAdmin } from '@models/admin/manga/manga-list-admin-model';
import { PaginatedList } from '@models/common';
import { environment } from '@env/environment';
import { GoodieCreate, MangaCreate, MangaDetailsAdminModel } from '@models/admin';
import { CarrouselMangaItem } from '@models/manga';


@Service()
export class MangaService {
  private readonly _httpClient = inject(HttpClient);

  getAllAdmin(
    page: number,
    limit: number,
    filterName: string | null,
    filterIsbn: string | null,
    filterAuthor: string | null,
    filterGenre: string | null,
    filterActive: boolean | null,
  ) {
    let params = new HttpParams().set('page', page).set('limit', limit);

    if (filterName) {
      params = params.set('name', filterName);
    }
    if (filterIsbn) {
      params = params.set('ISBN', filterIsbn);
    }
    if (filterAuthor) {
      params = params.set('author', filterAuthor);
    }
    if (filterGenre) {
      params = params.set('genre', filterGenre);
    }
    if (filterActive !== null) {
      params = params.set('active', filterActive);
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
    return this._httpClient.get<CarrouselMangaItem[]>(environment.apiUrl + `api/Manga/Carrousel`);
  }
  create(manga: MangaCreate) {
    const formData = new FormData();

    // Série
    formData.append('series.id', manga.series.id.toString());
    formData.append('series.name', manga.series.name);

    // Informations générales
    formData.append('summary', manga.summary);
    formData.append('isbn', manga.isbn);
    formData.append('priceVat', manga.priceVat.toString());
    formData.append('quantity', manga.quantity.toString());
    formData.append('volume', manga.volume);
    formData.append('releaseDate', manga.releaseDate);

    // Valeurs optionnelles
    formData.append('discountValue', manga.discountValue?.toString() ?? '');
    formData.append('stockAlert', manga.stockAlert?.toString() ?? '');

    // Genres
    manga.genres.forEach((genre, index) => {
      formData.append(`genres[${index}].id`, genre.id.toString());
      formData.append(`genres[${index}].name`, genre.name);
    });

    // Authors
    manga.authors.forEach((author, index) => {
      formData.append(`authors[${index}].id`, author.id.toString());
      formData.append(`authors[${index}].name`, author.name);
    });

    // Image
    if (manga.image) {
      formData.append('image', manga.image);
    }

    const debugData: any = {};
    // Vérification
    formData.forEach((value, key) => {
      debugData[key] = value instanceof File ? {
        name: value.name,
        size: value.size,
        type: value.type
      }
      :value;
    });
    console.log('FormData : ', debugData);
    return this._httpClient.post(
      environment.apiUrl + 'api/Manga/Add',
      formData
    );
  }
}
