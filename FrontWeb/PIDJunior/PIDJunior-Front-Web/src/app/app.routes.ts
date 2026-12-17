import { Routes } from '@angular/router';
import { adminGuard } from '@core/guards';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/authentication/authentication.routes').then((r) => r.routes),
  },
  {
    path: 'admin',
    canActivate: [adminGuard],
    loadChildren: () => import('./features/admin/admin.routes').then((r) => r.routes),
  },
];
