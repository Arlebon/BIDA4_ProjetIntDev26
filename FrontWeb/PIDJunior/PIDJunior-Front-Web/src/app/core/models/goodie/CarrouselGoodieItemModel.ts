import { GoodieTypeDetails } from '@models/goodie-type';

export interface CarrouselGoodieItem {
  id: number;
  titre: string;
  description: string;
  price: string;
  imagePath: string;
  goodietype: GoodieTypeDetails;
}
