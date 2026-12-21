import { AuthorDetails } from '@models/author';
import { GenreDetails } from '@models/genre';

export interface MangaListAdmin {
  id: number;
  name: string;
  authors: AuthorDetails[];
  genres: GenreDetails[];
  isbn: string;
  priceVAT: number;
  quantity: number;
  discountValue: number | null;

}
