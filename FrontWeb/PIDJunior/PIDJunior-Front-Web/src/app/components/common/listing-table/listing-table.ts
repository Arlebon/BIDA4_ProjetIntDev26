import { Component, input, output } from '@angular/core';
import { TableList } from '@models/common';
import { CardModule } from 'primeng/card';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { RouterLink } from '@angular/router';
import { CurrencyPipe, DatePipe, UpperCasePipe } from '@angular/common';

@Component({
  imports: [CardModule, TableModule, RouterLink, CurrencyPipe, UpperCasePipe, DatePipe],
  selector: 'app-listing-table',
  styleUrl: './listing-table.scss',
  templateUrl: './listing-table.html',
})
export class ListingTable {
  items = input.required<TableList>();

  loadItems = output<TableLazyLoadEvent>();

  onLoadItems(event: TableLazyLoadEvent) {
    this.loadItems.emit(event);
  }
}
