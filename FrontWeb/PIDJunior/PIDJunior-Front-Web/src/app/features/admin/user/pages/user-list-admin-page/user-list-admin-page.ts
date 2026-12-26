import { Component, inject, signal } from '@angular/core';
import { UserList } from '@models/admin';
import { TableList } from '@models/common';
import { CardModule } from 'primeng/card';
import { TableLazyLoadEvent } from 'primeng/table';
import { ListingTable, ConfirmDialog } from '@components/index';
import { UserService } from '@services/user-service';

@Component({
  imports: [CardModule, ListingTable, ConfirmDialog],
  selector: 'app-user-list-admin-page',
  styleUrl: './user-list-admin-page.scss',
  templateUrl: './user-list-admin-page.html',
})
export class UserListAdminPage {
  private readonly _userService = inject(UserService);

  private pendingAction: (() => void) | null = null;

  confirmDialogTitle = signal<string>('');
  confirmDialogMessage = signal<string>('');
  confirmDialogVisible = signal<boolean>(false);

  private lastTableEvent: TableLazyLoadEvent = {
    first: 0,
    rows: 20,
  };

  items = signal<TableList<UserList>>({
    elements: [],
    totalItems: 0,
    columns: [
      { field: 'username', header: "Nom d\'utilisateur" },
      { field: 'isAdmin', header: 'Est administrateur', pipe: 'bool' },
    ],
    filters: [],
    actions: [{ name: 'promote', label: 'Promouvoir admin' }],
    clickable: false,
  });

  actions = {
    promote: (id: number) => this.promote(id),
  };

  loadUsers(event: TableLazyLoadEvent) {
    this.lastTableEvent = event;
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

  onClickAction(id: number, actionName: any) {
    this.actions[actionName as keyof typeof this.actions](id);
  }

  promote(id: number) {
    this.confirmDialogTitle.set('Confirmation');
    this.confirmDialogMessage.set('Êtes-vous sûr de vouloir promouvoir cet utilisateur ?');
    this.confirmDialogVisible.set(true);

    this.pendingAction = () =>
      this._userService.promote(id).subscribe({
        next: () => {
          this.loadUsers(this.lastTableEvent);
        },
      });
  }

  onConfirmDialogChoice(choice: boolean) {
    this.confirmDialogVisible.set(false);

    const action = this.pendingAction;
    this.pendingAction = null;

    if (choice && action !== null) {
      action();
    }
  }
}
