import { Routes } from '@angular/router';
import { adminGuard } from '@core/guards';
import { HomeComponent } from './features/home/pages/home-page/home-page';

export const routes: Routes = [
  {
    path: '',
    loadChildren: () =>
      import('./features/home/home.routes').then((r) => r.routes),
  },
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
