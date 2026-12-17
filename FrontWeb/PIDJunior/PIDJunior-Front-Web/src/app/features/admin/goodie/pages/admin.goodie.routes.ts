import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./goodie-list-page/goodie-list-page').then((c) => c.GoodieListPage),
  },
];
