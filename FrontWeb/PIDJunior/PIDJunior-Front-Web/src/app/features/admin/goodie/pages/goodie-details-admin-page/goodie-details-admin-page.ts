import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { getImageUrl } from '@core/utils';
import { GoodieDetailsAdmin } from '@models/admin';
import { GoodieService } from '@services/goodie-service';
import { Card } from 'primeng/card';
import { ButtonDirective } from 'primeng/button';

@Component({
  imports: [Card, CurrencyPipe, DatePipe, ButtonDirective],
  selector: 'app-goodie-details-admin-page',
  styleUrl: './goodie-details-admin-page.scss',
  templateUrl: './goodie-details-admin-page.html',
})
export class GoodieDetailsAdminPage implements OnInit {
  private readonly _activatedRoute = inject(ActivatedRoute);
  private readonly _goodieService = inject(GoodieService);

  goodieId: number = -1;
  goodieImagePath: string = '';
  goodie = signal<GoodieDetailsAdmin | null>(null);

  ngOnInit(): void {
    this._activatedRoute.params.subscribe({
      next: (params) => {
        this.goodieId = params['id'];
        this._goodieService.getOneAdmin(this.goodieId).subscribe({
          next: (response) => {
            this.goodie.set(response);
            this.goodieImagePath = getImageUrl(this.goodie()!.imagePath);
          },
        });
      },
    });
  }
}
