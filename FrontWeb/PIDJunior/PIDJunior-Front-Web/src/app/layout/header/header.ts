import { Component, inject, signal } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { MenuModule } from 'primeng/menu';
import { MenuItem } from 'primeng/api';
import { Router } from '@angular/router';
import { AuthService } from '@services/auth-service';

@Component({
  imports: [ButtonModule, MenuModule],
  selector: 'app-header',
  styleUrl: './header.scss',
  templateUrl: './header.html',
})
export class Header {
  private _router = inject(Router);
  private _authService = inject(AuthService);

  isConnected = this._authService.isConnected;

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
