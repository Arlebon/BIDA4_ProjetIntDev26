import { NgComponentOutlet } from '@angular/common';
import { Component, inject, OnInit, Type } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ProductType } from '@core/enums';
import { GoodieCreatePage } from '@features/admin/goodie/pages/goodie-create-page/goodie-create-page';
import { MangaCreatePage } from '@features/admin/manga/pages/manga-create-page/manga-create-page';
import { AutoCompleteCompleteEvent, AutoCompleteModule } from 'primeng/autocomplete';
import { CardModule } from 'primeng/card';

@Component({
  imports: [CardModule, AutoCompleteModule, FormsModule, NgComponentOutlet],
  selector: 'app-product-create-base-page',
  styleUrl: './product-create-base-page.scss',
  templateUrl: './product-create-base-page.html',
})
export class ProductCreateBasePage implements OnInit {
  private readonly _activatedRoute = inject(ActivatedRoute);
  private readonly _router = inject(Router);

  productTypes: ProductType[] = Object.values(ProductType);
  selectedProductType: ProductType | null = null;
  filteredProductTypes: ProductType[] = [];

  productForms = {
    [ProductType.Manga]: MangaCreatePage,
    [ProductType.Goodie]: GoodieCreatePage,
  };

  selectedComponent : Type<unknown>  =MangaCreatePage;

  ngOnInit(): void {
    this._activatedRoute.paramMap.subscribe({
      next: (params) => {
        const type = params.get('type');
        this.selectedProductType =
          this.productTypes.find((t) => t.toLowerCase() === type?.toLowerCase()) ??
          ProductType.Manga;

        this.selectedComponent = this.productForms[this.selectedProductType];

        console.log('Type sélectionné :', this.selectedProductType);
        console.log('Composant sélectionné :', this.selectedComponent);
      },
    });
  }

  filterProductType(event: AutoCompleteCompleteEvent) {
    let query = event.query.toLowerCase();

    this.filteredProductTypes = this.productTypes.filter((type) =>
      type.toLowerCase().includes(query),
    );
  }

  onProductTypeChange() {
    if (this.selectedProductType) {
      this._router.navigate(['admin/product/create', this.selectedProductType.toLowerCase()]);
    }
  }
}
