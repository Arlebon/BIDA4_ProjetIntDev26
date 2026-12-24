import { SeriesAdminDetails } from '@models/admin/manga/series';
import { GenreAdminDetails } from '@models/admin/manga/genre';
import { AuthorAdminDetails } from '@models/admin/manga/author';

export interface MangaCreate {
  series: SeriesAdminDetails;
  summary: string;
  isbn: string;
  priceVat: number;
  quantity: number;
  volume:string;
  stockAlert: number | null;
  discountValue: number | null;
  releaseDate: string;
  genres: GenreAdminDetails[];
  authors: AuthorAdminDetails[];
  image: File | null;
}
