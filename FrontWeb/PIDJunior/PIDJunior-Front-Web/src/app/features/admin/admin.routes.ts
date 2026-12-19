import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'goodie',
    loadChildren: () => import('./goodie/admin.goodie.routes').then((r) => r.routes),
  },
  {
    path: 'product',
    loadChildren: () => import('./product/admin.product.routes').then((r) => r.routes),
  },
];
