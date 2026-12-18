import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./goodie-list-admin-page/goodie-list-admin-page').then((c) => c.GoodieListAdminPage),
  },
  {
    path: 'details/:id',
    loadComponent: () =>
      import('./goodie-details-admin-page/goodie-details-admin-page').then(
        (c) => c.GoodieDetailsAdminPage,
      ),
  },
];
