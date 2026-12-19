import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/product-list-admin-page/product-list-admin-page').then(
        (c) => c.ProductListAdminPage,
      ),
  },
];
