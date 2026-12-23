import { Component, inject, signal } from '@angular/core';
import { UserList } from '@models/admin';
import { TableList } from '@models/common';
import { CardModule } from 'primeng/card';
import { TableLazyLoadEvent } from 'primeng/table';
import { ListingTable } from '@components/index';
import { UserService } from '@services/user-service';

@Component({
  imports: [CardModule, ListingTable],
  selector: 'app-user-list-admin-page',
  styleUrl: './user-list-admin-page.scss',
  templateUrl: './user-list-admin-page.html',
})
export class UserListAdminPage {
  private readonly _userService = inject(UserService);

  items = signal<TableList<UserList>>({
    elements: [],
    totalItems: 0,
    columns: [
      { field: 'username', header: "Nom d\'utilisateur" },
      { field: 'isAdmin', header: 'Est administrateur', pipe: 'bool' },
    ],
    filters: [],
    actions: [],
    clickable: false,
  });

  loadUsers(event: TableLazyLoadEvent) {
    const limit = event.rows ?? 20;
    const page = Math.floor((event.first ?? 0) / limit) + 1;

    this._userService.getAllAdmin(page, limit).subscribe({
      next: (response) => {
        this.items.set({
          ...this.items(),
          elements: response.items,
          totalItems: response.totalItems,
        });
      },
    });
  }
}
