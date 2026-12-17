import { Component, signal } from '@angular/core';
import { ListingTable } from '../../../../../components/common/listing-table/listing-table';
import { TableList } from '@models/common';

@Component({
  imports: [ListingTable],
  selector: 'app-goodie-list-page',
  styleUrl: './goodie-list-page.scss',
  templateUrl: './goodie-list-page.html',
})
export class GoodieListPage {
  items = signal<TableList>;
}
