export interface GoodieCreate {
  name: string;
  description: string;
  ean: string;
  priceVat: number;
  quantity: number;
  stockAlert: number | null;
  discountValue: number | null;
  image: File | null;
  idType: number;
  releaseDate: string;
}
