import { Component, inject } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { MenuModule } from 'primeng/menu';
import { MenuItem } from 'primeng/api';
import { Router } from '@angular/router';

@Component({
  imports: [ButtonModule, MenuModule],
  selector: 'app-header',
  styleUrl: './header.scss',
  templateUrl: './header.html',
})
export class Header {
  private _router = inject(Router);

  userMenuItems: MenuItem[] = [
    { label: 'Se connecter', command: () => this._router.navigate(['/auth/login']) },
    { label: "S'enregistrer", command: () => this._router.navigate(['/auth/register']) },
  ];
}
