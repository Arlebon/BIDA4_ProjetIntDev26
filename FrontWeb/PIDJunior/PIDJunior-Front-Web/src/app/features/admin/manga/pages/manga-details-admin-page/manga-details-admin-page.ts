import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { getImageUrl } from '@core/utils';
import { MangaDetailsAdminModel } from '@models/admin';
import { MangaService } from '@services/manga-service';
import { Card } from 'primeng/card';
import { ButtonDirective } from 'primeng/button';

@Component({
  imports: [
    Card,
    CurrencyPipe,
    DatePipe,
    ButtonDirective
  ],
  selector: 'app-manga-details-admin-page',
  styleUrl: './manga-details-admin-page.scss',
  templateUrl: './manga-details-admin-page.html',
})
export class MangaDetailsAdminPage implements OnInit {
  private readonly _activatedRoute = inject(ActivatedRoute);
  private readonly _mangaService = inject(MangaService);

  mangaId: number = -1;
  mangaImagePath: string = '';

  mangaDiscountPriceVAT: number = 0;
  mangaDiscountPriceExVAT: number = 0;

  authorsNames: string = '';
  genresNames: string = '';

  manga = signal<MangaDetailsAdminModel | null>(null);

  ngOnInit(): void {
    this._activatedRoute.params.subscribe({
      next: (params) => {
        this.mangaId = Number(params['id']);

        this._mangaService.getOneAdmin(this.mangaId).subscribe({
          next: (response) => {
            this.manga.set(response);

            this.mangaImagePath = getImageUrl(response.imagePath);

            this.authorsNames =
              response.authors?.map(a => a.name).join(', ')||'Aucun auteur';

            this.genresNames =
              response.genres?.map(g => g.name).join(', ') ||'Aucun genre';

            if (response.discountValue) {
              this.mangaDiscountPriceVAT =
                response.priceVAT * (1 - response.discountValue / 100);

              this.mangaDiscountPriceExVAT =
                response.priceExVAT * (1 - response.discountValue / 100);
            }
          },
        });
      },
    });
  }
}
