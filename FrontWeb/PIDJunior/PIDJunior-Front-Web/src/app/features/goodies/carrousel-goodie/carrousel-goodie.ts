import { Component, input } from '@angular/core';
import { CarouselModule } from 'primeng/carousel';
import { ChevronLeft } from '@primeicons/angular/chevron-left';
import { ChevronRight } from '@primeicons/angular/chevron-right';
import { ButtonDirective } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { CarrouselGoodieItem } from '@models/goodie';

@Component({
  selector: 'app-carrousel-goodie',
  standalone: true,
  imports: [CarouselModule, ChevronLeft, ChevronRight, CardModule, ButtonDirective],
  templateUrl: './carrousel-goodie.html',
  styleUrl: './carrousel-goodie.scss',
})
export class CarrouselGoodieComponent {
  titreSection = input.required<string>();
  items = input.required<CarrouselGoodieItem[]>();

  }

