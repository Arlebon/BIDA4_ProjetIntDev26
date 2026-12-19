import { ProductType } from '@core/enums';

export interface ProductListAdmin {
  id: number;
  name: string;
  ean: string;
  priceVAT: number;
  quantity: number;
  discountValue?: number;
  productType: ProductType;
}
