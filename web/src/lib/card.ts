import type { CardDto } from "@/api/types";

/** A blank donor card with the same defaults the Add form starts from. */
export function emptyCard(): CardDto {
  return {
    id: "", externalId: null, name: "", donorType: "Sperm",
    gender: null, age: null, ageGroup: null, height: null, heightGroup: null,
    blood: null, eyes: null, hair: null, passport: null, location: null,
    moreInformation: null, analysis: null, amh: null, eggs: null,
    tags: [], price: null, source: null, contacts: null,
    notes: null, ownerNotes: null, videoUrl: null,
    mainPhotoId: null, createdAt: "", updatedAt: "",
  };
}

// User-editable nullable/text fields. Excludes server-managed/computed fields
// (id, createdAt, updatedAt, ageGroup, heightGroup, mainPhotoId) and donorType
// (defaults to "Sperm"; it is derived from gender on save).
const DIRTY_FIELDS: (keyof CardDto)[] = [
  "externalId", "gender", "age", "height", "blood", "eyes", "hair",
  "passport", "location", "moreInformation", "analysis", "amh", "eggs",
  "price", "source", "contacts", "notes", "ownerNotes", "videoUrl",
];

/** True when the user has entered anything worth remembering as a draft. */
export function isDraftDirty(card: CardDto): boolean {
  if (card.name.trim() !== "") return true;
  if (Array.isArray(card.tags) && card.tags.length > 0) return true;
  return DIRTY_FIELDS.some((k) => {
    const v = card[k];
    return v !== null && v !== undefined && v !== "";
  });
}
