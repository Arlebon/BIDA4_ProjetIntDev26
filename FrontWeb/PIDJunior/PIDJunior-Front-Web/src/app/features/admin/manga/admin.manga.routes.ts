import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/manga-list-admin-page/manga-list-admin-page').then(
        (c) => c.MangaListAdminPage,
      ),
  },
  {
    path: 'details/:id',
    loadComponent: () =>
      import('./pages/manga-details-admin-page/manga-details-admin-page').then(
        (c) => c.MangaDetailsAdminPage,
      ),
  },
];
