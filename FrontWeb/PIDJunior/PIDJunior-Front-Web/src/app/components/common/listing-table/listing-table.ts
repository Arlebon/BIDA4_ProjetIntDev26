import { Component, input, output } from '@angular/core';
import { TableList } from '@models/common';
import { CardModule } from 'primeng/card';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { RouterLink } from '@angular/router';
import { CurrencyPipe, DatePipe, UpperCasePipe } from '@angular/common';
import { ButtonModule } from 'primeng/button';

@Component({
  imports: [
    CardModule,
    TableModule,
    RouterLink,
    CurrencyPipe,
    UpperCasePipe,
    DatePipe,
    ButtonModule,
  ],
  selector: 'app-listing-table',
  styleUrl: './listing-table.scss',
  templateUrl: './listing-table.html',
})
export class ListingTable<T> {
  items = input.required<TableList<T>>();

  loadItems = output<TableLazyLoadEvent>();
  clickAction = output<[number, string]>();

  onLoadItems(event: TableLazyLoadEvent) {
    this.loadItems.emit(event);
  }

  onClickAction(event: [number, string]) {
    this.clickAction.emit(event);
  }
}
