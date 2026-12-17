export interface TableFilter {
  field: string;
  placeholder: string;
  type: string;
  matchMode: 'contains' | 'equals' | 'gt' | 'lt';
}
