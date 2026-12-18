import { GoodieTypeDetails } from '@models/goodie-type';

export interface GoodieDetailsAdmin {
  id: number;
  name: string;
  description: string;
  ean: string;
  priceExVAT: number;
  priceVAT: number;
  quantity: number;
  stockAlert?: number;
  discountValue?: number;
  type: GoodieTypeDetails;
  imagePath: string;
  releaseDate: string;
}
