import { seriesDetails } from '@models/series';
import { authorDetails } from '@models/author';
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
  series: seriesDetails;
  authors: authorDetails[];
  genres: GenreDetails[];
}
