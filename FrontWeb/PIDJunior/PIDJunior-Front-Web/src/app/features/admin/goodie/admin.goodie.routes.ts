import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/goodie-list-admin-page/goodie-list-admin-page').then(
        (c) => c.GoodieListAdminPage,
      ),
  },
  {
    path: 'details/:id',
    loadComponent: () =>
      import('./pages/goodie-details-admin-page/goodie-details-admin-page').then(
        (c) => c.GoodieDetailsAdminPage,
      ),
  },
  {
    path: 'update/:id',
    loadComponent: () =>
      import('./pages/goodie-update-page/goodie-update-page').then((c) => c.GoodieUpdatePage),
  },
];
