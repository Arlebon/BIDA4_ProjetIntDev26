import { SeriesDetails } from '@models/series';
import { AuthorDetails } from '@models/author';
import { GenreDetails } from '@models/genre';

export interface MangaDetailsAdminModel {
  id: number;
  priceExVAT: number;
  priceVAT: number;
  quantity: number;
  stockAlert?: number;
  discountValue?: number;
  imagePath: string;
  isbn: string;
  summary: string;
  volume: string;
  releaseDate: string;
  series: SeriesDetails;
  authors: AuthorDetails[];
  genres: GenreDetails[];
}
