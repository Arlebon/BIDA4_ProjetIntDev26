import { Routes } from '@angular/router';
import { visitorGuard } from '@core/guards';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [visitorGuard],
    loadComponent: () => import('./pages/login-page/login-page').then((c) => c.LoginPage),
  },
  {
    path: 'register',
    canActivate: [visitorGuard],
    loadComponent: () => import('./pages/register-page/register-page').then((c) => c.RegisterPage),
  },
];
