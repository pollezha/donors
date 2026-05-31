export type DonorType = "Sperm" | "Egg";
export type PhotoCategory = "Main" | "Gallery" | "Childhood";

export interface CardDto {
  id: string;
  externalId: number | null;
  name: string;
  donorType: DonorType;
  gender: string | null;
  age: number | null;
  ageGroup: string | null;
  height: number | null;
  heightGroup: string | null;
  blood: string | null;
  eyes: string | null;
  hair: string | null;
  passport: string | null;
  location: string | null;
  moreInformation: string | null;
  analysis: string | null;
  amh: string | null;
  eggs: string | null;
  tags: string[];
  price: string | null;
  source: string | null;
  contacts: string | null;
  notes: string | null;
  ownerNotes: string | null;
  videoUrl: string | null;
  mainPhotoId: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface PageEnvelope<T> {
  items: T[];
  page: number;
  pageSize: number;
  total: number;
}

export interface PhotoDto {
  id: string;
  donorId: string;
  category: PhotoCategory;
  orderIndex: number;
  url: string | null;
  contentType: string | null;
  createdAt: string;
}
