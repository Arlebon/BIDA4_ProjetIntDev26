import { Component, inject, signal } from '@angular/core';
import { CarrouselMangaComponent } from '@features/manga/carrousel-manga/carrousel-manga';
import { CarrouselMangaItem} from '@models/manga';
import { MangaService } from '@services/manga-service';
import { GoodieService } from '@services/goodie-service';
import { CarrouselGoodieComponent} from '@features/goodies/carrousel-goodie/carrousel-goodie';
import { CarrouselGoodieItem } from '@models/goodie';

@Component({
  selector: 'app-home',
  imports: [CarrouselMangaComponent, CarrouselGoodieComponent, CarrouselGoodieComponent],
  templateUrl: './home-page.html',
  styleUrl: './home-page.scss',
})
export class HomeComponent {
  private readonly _mangaService = inject(MangaService);
  private readonly _goodieService = inject(GoodieService);
  mangaCarrousel = signal<CarrouselMangaItem[]>([]);
  goodieCarrousel = signal<CarrouselGoodieItem[]>([]);

  ngOnInit() {
    this._mangaService.getCarrouselItem().subscribe((data) => {
      this.mangaCarrousel.set(data);
    });
   /* this._goodieService.getCarrouselitem().subscribe((data) => {
      this.goodieCarrousel.set(data);
    });*/
  }
  /*actualites: CarrouselMangaItem[] = [
    {
      id: 1,
      titre: 'One Piece, Tome 5',
      description: 'Découvrez nos dernières actualités. vjnrekbnetbzjntironjiznbvjnskfdvskqjnvkrjenkjenqrkjvnekqjvnkejnvrkjeanvkjenrkvjnkjnqkjvnekqjnvjibfididbijbuisbrirthirushbiturhbiurshiuhriuthtrnbirtenjibnrenrijebntrnejrvnbienriubneizuvneibneiuni fhdbuhqb uhdbsu hbuds bugb uhsb ufhbuh bu',
      price: '60$',
      url: 'https://covers.openlibrary.org/b/isbn/2723489949-L.jpg',
      authors: ['Oda', 'miku'],
      genres: ['shonen', 'adventure'],
    },
    {
      id: 2,
      titre: 'Actualité 2',
      description: 'Les nouveautés de notre plateforme.',
      price: '50',
      url: 'https://covers.openlibrary.org/b/isbn/2723489949-L.jpg',
      authors: ['Oda', 'miku'],
      genres: ['shonen', 'adventure'],
    },
    {
      id: 3,
      titre: 'Actualité 3',
      description: 'Nos prochains événements.',
      price: '50',
      url: 'https://covers.openlibrary.org/b/isbn/2723489949-L.jpg',
      authors: ['Oda', 'miku'],
      genres: ['shonen', 'adventure'],
    },
  ];

  services: CarrouselMangaItem[] = [
    {
      id: 1,
      titre: 'One Piece, Tome 5',
      description: 'Découvrez nos dernières actualités. vjnrekbnetbzjntironjiznbvjnskfdvskqjnvkrjenkjenqrkjvnekqjvnkejnvrkjeanvkjenrkvjnkjnqkjvnekqjnvjibfididbijbuisbrirthirushbiturhbiurshiuhriuthtrnbirtenjibnrenrijebntrnejrvnbienriubneizuvneibneiuni fhdbuhqb uhdbsu hbuds bugb uhsb ufhbuh bu',
      price: '60$',
      url: 'https://covers.openlibrary.org/b/isbn/2723489949-L.jpg',
      authors: ['Oda', 'miku'],
      genres: ['shonen', 'adventure'],
    },
    {
      id: 2,
      titre: 'Actualité 2',
      description: 'Les nouveautés de notre plateforme.',
      price: '50',
      url: 'https://covers.openlibrary.org/b/isbn/2723489949-L.jpg',
      authors: ['Oda', 'miku'],
      genres: ['shonen', 'adventure'],
    },
    {
      id: 3,
      titre: 'Actualité 3',
      description: 'Nos prochains événements.',
      price: '50',
      url: 'https://covers.openlibrary.org/b/isbn/2723489949-L.jpg',
      authors: ['Oda', 'miku'],
      genres: ['shonen', 'adventure'],
    },
  ];
   projets: CarrouselItem[] = [
    {
      id: 6,
      titre: 'Projet 1',
      description: 'Présentation de notre premier projet.',
    },
    {
      id: 7,
      titre: 'Projet 2',
      description: 'Présentation de notre deuxième projet.',
    },
  ];
  informations: CarrouselItem[] = [
    {
      id: 8,
      titre: 'Information 1',
      description: 'Informations pratiques.',
    },
    {
      id: 9,
      titre: 'Information 2',
      description: 'Informations complémentaires.',
    },
  ];*/
}
