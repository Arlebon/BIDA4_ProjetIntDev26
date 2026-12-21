import { Component, input, Input } from '@angular/core';
import { CarouselModule } from 'primeng/carousel';
import { ChevronLeft } from '@primeicons/angular/chevron-left';
import { ChevronRight } from '@primeicons/angular/chevron-right';
import { ButtonDirective } from 'primeng/button';
import { CardModule } from 'primeng/card';

export interface CarrouselItem {
  id: number;
  titre: string;
  description: string;
  price : string;
  url : string;
}

@Component({
  selector: 'app-carrousel',
  standalone: true,
  imports: [CarouselModule, ChevronLeft, ChevronRight, CardModule, ButtonDirective],
  templateUrl: './carrousel.html',
  styleUrl: './carrousel.scss',
})
export class CarrouselComponent {
  titreSection = input.required<string>();
  items = input.required<CarrouselItem[]>();
}
