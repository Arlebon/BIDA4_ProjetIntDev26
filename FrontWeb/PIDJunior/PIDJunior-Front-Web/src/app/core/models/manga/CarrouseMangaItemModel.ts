import { GenreDetails } from '@models/genre';
import { AuthorDetails } from '@models/author';

export interface CarrouselMangaItem {
  id: number;
  titre: string;
  description: string;
  price: number;
  imagePath: string;
  authors: AuthorDetails[];
  genres: GenreDetails[];
}
