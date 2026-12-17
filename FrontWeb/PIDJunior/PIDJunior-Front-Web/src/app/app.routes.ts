import { Routes } from '@angular/router';
import { HomeComponent } from './features/Home/pages/home-page/home-page';

export const routes: Routes = [
  {
    path:'',
    component: HomeComponent
  },
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/authentication/authentication.routes').then((r) => r.routes),
  },
];
