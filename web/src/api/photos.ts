import { api } from "./client";
import type { PhotoCategory, PhotoDto } from "./types";

export async function listPhotos(donorId: string): Promise<PhotoDto[]> {
  const r = await api.get("/photos", { params: { donorId } });
  return r.data;
}

export function photoContentUrl(id: string): string {
  return `/api/photos/${id}/content`;
}

export async function uploadPhoto(
  donorId: string, file: File, category: PhotoCategory, orderIndex: number,
): Promise<PhotoDto> {
  const fd = new FormData();
  fd.append("file", file);
  fd.append("donorId", donorId);
  fd.append("category", category);
  fd.append("orderIndex", String(orderIndex));
  const r = await api.post("/photos", fd);
  return r.data;
}

export async function deletePhoto(id: string): Promise<boolean> {
  try {
    await api.delete(`/photos/${id}`);
    return true;
  } catch (e: any) {
    if (e?.response?.status === 404) return false;
    throw e;
  }
}
