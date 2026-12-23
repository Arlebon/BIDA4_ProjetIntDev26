export interface TableColumn {
  field: string;
  header: string;
  pipe?: 'currency' | 'date' | 'uppercase' | 'percent' | 'list' | 'bool';
}
