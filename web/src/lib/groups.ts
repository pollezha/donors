// Single source of truth for the age/height buckets. These values are used both
// for the catalog filters and for deriving CardDto.ageGroup / heightGroup from
// age / height (the backend stores them as plain strings; the frontend computes
// them so they stay consistent and are never hand-entered).

export const AGE_GROUPS: string[] = ["18-24", "25-34", "35-44", "45+"];
export const HEIGHT_GROUPS: string[] = ["<160", "160-169", "170-179", "180+"];

export function computeAgeGroup(age: number | null | undefined): string | null {
  if (age === null || age === undefined) return null;
  if (age <= 24) return "18-24";
  if (age <= 34) return "25-34";
  if (age <= 44) return "35-44";
  return "45+";
}

export function computeHeightGroup(height: number | null | undefined): string | null {
  if (height === null || height === undefined) return null;
  if (height < 160) return "<160";
  if (height <= 169) return "160-169";
  if (height <= 179) return "170-179";
  return "180+";
}

// Donor type follows gender: Male donates sperm, Female donates eggs.
// Returns null when gender is unset, so callers can keep the existing type.
export function computeDonorType(gender: string | null | undefined): "Sperm" | "Egg" | null {
  if (gender === "Male") return "Sperm";
  if (gender === "Female") return "Egg";
  return null;
}
