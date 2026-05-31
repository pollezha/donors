// Reference dictionaries (справочники) for selectable fields. Centralized so the
// catalog filters and the donor edit form share ONE source of options — and large
// enough to be useful (the previous hand-typed sets were tiny).

export const EYE_COLORS: string[] = [
  "Amber", "Blue", "Brown", "Green", "Grey", "Hazel", "Black",
];

export const HAIR_COLORS: string[] = [
  "Black", "Blonde", "Brown", "Brunette", "Auburn", "Red", "Chestnut", "Grey", "White", "Bald",
];

// ISO 3166-1 alpha-2 codes. Country NAMES are derived via Intl.DisplayNames so we
// don't hand-maintain ~190 names, and the English names match existing stored data
// (e.g. "RU" -> "Russia", "CN" -> "China").
const COUNTRY_CODES =
  "AD AE AF AG AL AM AO AR AT AU AZ BA BB BD BE BF BG BH BI BJ BN BO BR BS BT BW BY BZ \
CA CD CG CH CI CL CM CN CO CR CU CV CY CZ DE DJ DK DM DO DZ EC EE EG ER ES ET FI FJ FM \
FR GA GB GD GE GH GM GN GQ GR GT GW GY HN HR HT HU ID IE IL IN IQ IR IS IT JM JO JP KE \
KG KH KI KM KN KP KR KW KZ LA LB LC LI LK LR LS LT LU LV LY MA MC MD ME MG MH MK ML MM \
MN MR MT MU MV MW MX MY MZ NA NE NG NI NL NO NP NR NZ OM PA PE PG PH PK PL PT PW PY QA \
RO RS RU RW SA SB SC SD SE SG SI SK SL SM SN SO SR SS ST SV SY SZ TD TG TH TJ TL TM TN \
TO TR TT TV TZ UA UG US UY UZ VA VC VE VN VU WS YE ZA ZM ZW"
    .split(/\s+/)
    .filter(Boolean);

function regionNames(): { of(code: string): string | undefined } | null {
  try {
    // fallback:"none" -> returns undefined for unknown codes instead of echoing them.
    return new Intl.DisplayNames(["en"], { type: "region", fallback: "none" });
  } catch {
    return null;
  }
}

export interface Country {
  cc: string;
  name: string;
}

export const COUNTRIES: Country[] = (() => {
  const dn = regionNames();
  const list: Country[] = COUNTRY_CODES.map((cc) => ({
    cc,
    name: (dn?.of(cc) ?? cc),
  }));
  return list.sort((a, b) => a.name.localeCompare(b.name));
})();

export const COUNTRY_TO_CC: Record<string, string> = Object.fromEntries(
  COUNTRIES.map((c) => [c.name, c.cc]),
);

// Passport (nationality) and Location both pick from the full country list.
export const PASSPORTS: string[] = COUNTRIES.map((c) => c.name);
export const LOCATIONS: string[] = PASSPORTS;
