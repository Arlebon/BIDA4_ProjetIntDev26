import { Component } from '@angular/core';
import { ListingTable } from '../../../../../components/common/listing-table/listing-table';
import { CardModule } from 'primeng/card';
import { CheckboxModule } from 'primeng/checkbox';
import { FormsModule } from '@angular/forms';
import { ButtonDirective } from 'primeng/button';

@Component({
  imports: [ListingTable, CardModule , CheckboxModule,FormsModule,ButtonDirective],
  selector: 'app-manga-list-admin-page',
  styleUrl: './manga-list-admin-page.scss',
  templateUrl: './manga-list-admin-page.html',
})
export class MangaListAdminPage {









}
