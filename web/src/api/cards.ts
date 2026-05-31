import { api } from "./client";
import type { CardDto, PageEnvelope } from "./types";

export interface ListParams {
  search?: string;
  type?: "Sperm" | "Egg" | null;
  sortBy?: string;
  order?: "asc" | "desc";
  page?: number;
  pageSize?: number;
}

export async function listCards(p: ListParams = {}): Promise<PageEnvelope<CardDto>> {
  const params: Record<string, string | number> = {};
  if (p.search) params.search = p.search;
  if (p.type) params.type = p.type;
  if (p.sortBy) params.sortBy = p.sortBy;
  if (p.order) params.order = p.order;
  if (p.page) params.page = p.page;
  if (p.pageSize) params.pageSize = p.pageSize;
  const r = await api.get("/cards", { params });
  return r.data;
}

export async function getCard(id: string): Promise<CardDto | null> {
  try {
    const r = await api.get(`/cards/${id}`);
    return r.data;
  } catch (e: any) {
    if (e?.response?.status === 404) return null;
    throw e;
  }
}

export async function createCard(body: Partial<CardDto> & { name: string; donorType: "Sperm" | "Egg" }): Promise<CardDto> {
  const r = await api.post("/cards", body);
  return r.data;
}

export async function updateCard(id: string, body: Partial<CardDto> & { name: string; donorType: "Sperm" | "Egg" }): Promise<CardDto | null> {
  try {
    const r = await api.put(`/cards/${id}`, body);
    return r.data;
  } catch (e: any) {
    if (e?.response?.status === 404) return null;
    throw e;
  }
}

export async function deleteCard(id: string): Promise<boolean> {
  try {
    await api.delete(`/cards/${id}`);
    return true;
  } catch (e: any) {
    if (e?.response?.status === 404) return false;
    throw e;
  }
}
