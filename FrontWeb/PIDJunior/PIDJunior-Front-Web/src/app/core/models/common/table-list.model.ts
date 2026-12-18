import { TableAction } from './table-action.model';
import { TableColumn } from './table-column.model';
import { TableFilter } from './table-filter.model';

export interface TableList {
  elements: {
    id: number;
    [key: string]: any;
  }[];
  totalItems: number;
  columns: TableColumn[];
  filters: TableFilter[];
  actions: TableAction[];
  clickable: boolean;
}
