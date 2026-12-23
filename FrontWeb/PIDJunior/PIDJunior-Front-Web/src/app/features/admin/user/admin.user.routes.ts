import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/user-list-admin-page/user-list-admin-page').then((c) => c.UserListAdminPage),
  },
];
