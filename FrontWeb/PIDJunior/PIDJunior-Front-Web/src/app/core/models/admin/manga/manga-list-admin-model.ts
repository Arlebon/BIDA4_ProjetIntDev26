export interface MangaListAdmin {
  id: number;
  name: string;
  author: string;
  genre: string;
  ean: string;
  priceVAT: number;
  quantity: number;
  discountValue: number | null;

}
