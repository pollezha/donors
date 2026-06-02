import { defineStore } from "pinia";
import type { CardDto, PhotoCategory } from "@/api/types";
import { emptyCard, isDraftDirty } from "@/lib/card";

/** A photo chosen for a new donor but not yet uploaded (deferred until save). */
export interface PendingPhoto {
  tempId: string;
  category: PhotoCategory;
  file: File;
  url: string;
}

const STORAGE_KEY = "donors:draft:new";

interface State {
  fields: CardDto | null;        // persisted snapshot (mirrored to localStorage)
  pendingPhotos: PendingPhoto[]; // in-memory only (File objects can't be serialized)
  updatedAt: number;             // Phase 2: read by the Redis sync layer to detect staleness
  tempCounter: number;           // stable pending-photo ids without Math.random/Date
}

export const useDraftStore = defineStore("draft", {
  state: (): State => ({ fields: null, pendingPhotos: [], updatedAt: 0, tempCounter: 0 }),
  getters: {
    hasDraft: (s): boolean =>
      (s.fields !== null && isDraftDirty(s.fields)) || s.pendingPhotos.length > 0,
  },
  actions: {
    /** Restore the persisted text draft on app startup. */
    hydrate() {
      try {
        const raw = localStorage.getItem(STORAGE_KEY);
        if (!raw) return;
        const parsed = JSON.parse(raw) as { fields?: Partial<CardDto>; updatedAt?: number };
        if (parsed && parsed.fields) {
          // Backfill into a complete CardDto so a partial/older-shaped persisted
          // object can't make downstream consumers (isDraftDirty) throw.
          this.fields = { ...emptyCard(), ...parsed.fields };
          this.updatedAt = parsed.updatedAt ?? 0;
        }
      } catch {
        // Corrupt JSON → treat as no draft.
      }
    },
    /** Update the text snapshot; persist only if there's something worth keeping. */
    setFields(card: CardDto) {
      this.fields = { ...card };
      this.updatedAt = Date.now();
      try {
        if (isDraftDirty(this.fields)) {
          localStorage.setItem(
            STORAGE_KEY,
            JSON.stringify({ fields: this.fields, updatedAt: this.updatedAt }),
          );
        } else {
          localStorage.removeItem(STORAGE_KEY);
        }
      } catch {
        // localStorage unavailable/full → keep in memory for this session.
      }
    },
    addPendingPhoto(category: PhotoCategory, file: File) {
      // Main is single-valued: replacing it drops any prior pending Main preview.
      if (category === "Main") {
        this.pendingPhotos = this.pendingPhotos.filter((p) => {
          if (p.category === "Main") { URL.revokeObjectURL(p.url); return false; }
          return true;
        });
      }
      this.tempCounter += 1;
      this.pendingPhotos.push({
        tempId: `draft-${this.tempCounter}`, category, file, url: URL.createObjectURL(file),
      });
    },
    removePendingPhoto(tempId: string) {
      const i = this.pendingPhotos.findIndex((p) => p.tempId === tempId);
      if (i !== -1) {
        URL.revokeObjectURL(this.pendingPhotos[i].url);
        this.pendingPhotos.splice(i, 1);
      }
    },
    /** Discard the whole draft (fields + photos + localStorage). */
    clear() {
      for (const p of this.pendingPhotos) URL.revokeObjectURL(p.url);
      this.pendingPhotos = [];
      this.fields = null;
      this.updatedAt = 0;
      try { localStorage.removeItem(STORAGE_KEY); } catch { /* ignore */ }
    },
  },
});
