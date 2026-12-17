export interface GoodieListAdmin {
  id: number;
  name: string;
  ean: string;
  priceVAT: number;
  quantity: number;
  discountValue: number | null;
}
