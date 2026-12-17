import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'goodie',
    loadChildren: () => import('./goodie/pages/admin.goodie.routes').then((r) => r.routes),
  },
];
