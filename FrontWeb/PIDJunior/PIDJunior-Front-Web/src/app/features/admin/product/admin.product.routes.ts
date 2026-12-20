import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/product-list-admin-page/product-list-admin-page').then(
        (c) => c.ProductListAdminPage,
      ),
  },
  {
    path: 'create/:type',
    loadComponent: () =>
      import('./pages/product-create-base-page/product-create-base-page').then(
        (c) => c.ProductCreateBasePage,
      ),
  },
];
