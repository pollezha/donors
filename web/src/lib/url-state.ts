export interface FilterState {
  donorType: string | null;
  ageGroups?: string[];
  heightGroups?: string[];
  blood?: string[];
  eyes?: string[];
  hair?: string[];
  passport?: string[];
  location?: string[];
  tags?: string[];
  search: string;
  page: number;
  pageSize: number;
}

const MULTI_KEYS = ["ageGroups","heightGroups","blood","eyes","hair","passport","location","tags"] as const;
const KEY_TO_QUERY: Record<string, string> = {
  donorType: "type", ageGroups: "age", heightGroups: "height", blood: "blood",
  eyes: "eyes", hair: "hair", passport: "passport", location: "location", tags: "tags",
  search: "search",
};

export function parseFiltersFromQuery(q: Record<string, string | string[] | undefined>): FilterState {
  const get = (k: string) => {
    const v = q[k];
    return Array.isArray(v) ? v[0] : v;
  };
  const result: FilterState = {
    donorType: get("type") ?? null,
    search: get("search") ?? "",
    page: Number(get("page") ?? 1),
    pageSize: Number(get("pageSize") ?? 24),
  };
  for (const k of MULTI_KEYS) {
    const v = get(KEY_TO_QUERY[k]);
    if (v) (result as unknown as Record<string, unknown>)[k] = v.split(",").filter(Boolean);
  }
  return result;
}

export function filtersToQuery(f: FilterState): Record<string, string> {
  const out: Record<string, string> = {};
  if (f.donorType) out.type = f.donorType;
  for (const k of MULTI_KEYS) {
    const v = (f as unknown as Record<string, unknown>)[k] as string[] | undefined;
    if (v && v.length > 0) out[KEY_TO_QUERY[k]] = v.join(",");
  }
  if (f.search) out.search = f.search;
  return out;
}
