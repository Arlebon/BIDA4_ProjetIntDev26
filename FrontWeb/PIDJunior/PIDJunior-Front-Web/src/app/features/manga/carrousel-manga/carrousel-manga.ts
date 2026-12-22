import { Component, input } from '@angular/core';
import { CarouselModule } from 'primeng/carousel';
import { ChevronLeft } from '@primeicons/angular/chevron-left';
import { ChevronRight } from '@primeicons/angular/chevron-right';
import { ButtonDirective } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { CarrouselMangaItem } from '@models/manga';
import { GenreDetails } from '@models/genre';
import { AuthorDetails } from '@models/author';

@Component({
  selector: 'app-carrousel-manga',
  standalone: true,
  imports: [CarouselModule, ChevronLeft, ChevronRight, CardModule, ButtonDirective],
  templateUrl: './carrousel-manga.html',
  styleUrl: './carrousel-manga.scss',
})
export class CarrouselMangaComponent {
  titreSection = input.required<string>();
  items = input.required<CarrouselMangaItem[]>();

  getAuthors(authors: AuthorDetails[]): string {
    return authors.map(author=> author.name).join(', ');
  }
  getGenres(genres: GenreDetails[]): string {
    return genres.map(genre => genre.name).join(', ');
  }
}
