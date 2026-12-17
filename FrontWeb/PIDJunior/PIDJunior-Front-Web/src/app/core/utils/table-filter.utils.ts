import { TableLazyLoadEvent } from 'primeng/table';

export function getFilterValue(filters: TableLazyLoadEvent['filters'], field: string) {
  const filter = filters?.[field];

  return (Array.isArray(filter) ? filter[0] : filter)?.value ?? '';
}
