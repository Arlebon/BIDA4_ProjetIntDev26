import { Component, computed, inject, signal } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { MenuModule } from 'primeng/menu';
import { MenuItem } from 'primeng/api';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '@services/auth-service';
import { AdminNavbar } from '../admin-navbar/admin-navbar';

@Component({
  imports: [ButtonModule, MenuModule, AdminNavbar, RouterLink],
  selector: 'app-header',
  styleUrl: './header.scss',
  templateUrl: './header.html',
})
export class Header {
  private _router = inject(Router);
  private _authService = inject(AuthService);

  isConnected = this._authService.isConnected;
  isAdmin = computed(() => this._authService.role() === 'Admin');

  anonymousMenuItems: MenuItem[] = [
    { label: 'Se connecter', command: () => this._router.navigate(['/auth/login']) },
    { label: "S'enregistrer", command: () => this._router.navigate(['/auth/register']) },
  ];
  userMenuItems: MenuItem[] = [
    {
      label: 'Se déconnecter',
      command: () => {
        this._authService.logout();
        this._router.navigate(['/']);
      },
    },
  ];
}
