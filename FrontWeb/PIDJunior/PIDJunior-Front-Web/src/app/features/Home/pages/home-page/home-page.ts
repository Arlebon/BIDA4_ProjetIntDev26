import { Component } from '@angular/core';
import { CarousselComponent, CarrouselItem } from '../../../../components/carrousel/carrousel';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CarousselComponent],
  templateUrl: './home-page.html',
  styleUrl: './home-page.scss',
})
export class HomeComponent {
  actualites: CarrouselItem[] = [
    {
      id: 1,
      titre: 'Actualité 1',
      description: 'Découvrez nos dernières actualités.',
    },
    {
      id: 2,
      titre: 'Actualité 2',
      description: 'Les nouveautés de notre plateforme.',
    },
    {
      id: 3,
      titre: 'Actualité 3',
      description: 'Nos prochains événements.',
    },
  ];

  services: CarrouselItem[] = [
    {
      id: 4,
      titre: 'Service 1',
      description: 'Présentation de notre premier service.',
    },
    {
      id: 5,
      titre: 'Service 2',
      description: 'Découvrez nos prestations.',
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
  ];
}
