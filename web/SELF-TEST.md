# Manual Self-Test Checklist (Phase K — Task 29)

## Step 1: Full dev stack smoke

```bash
docker compose up -d --build
# Open http://localhost:5173 and log in
```

## Step 2: Verification matrix

Run through the checklist in a browser (preferably Chrome + iPad simulation via DevTools):

- [ ] `/login` renders; wrong credentials show an error; correct credentials redirect to `/`
- [ ] Catalogue loads; skeleton is shown during loading
- [ ] 2-column grid on iPad/desktop, 1-column on mobile (DevTools 375 px)
- [ ] Card shows: 4:3 photo, flag top-left, name + gender + age overlay, 4 pills, location left, price green right
- [ ] Filter pills scroll horizontally; clicking opens a popover; counter appears on selection; pill turns black
- [ ] "Reset all" appears when active filters exist; one click clears everything
- [ ] URL updates on filter change (`?type=Sperm&eyes=Green,Blue`)
- [ ] Opening a donor by clicking a card adds `?donor=recXXX` to the URL; modal displays; browser Back closes the modal
- [ ] Modal: 8 sections visible; Medical section is dimmed for a Sperm donor in view mode
- [ ] Edit → fields become editable; Save persists to the backend; Cancel rolls back
- [ ] FAB in the bottom-right corner opens an empty modal in edit mode; Save creates a new donor
- [ ] **Main-photo replace flow**: open an existing donor with a Main photo in edit mode → upload a new photo via the camera/file input → click Save → verify the old Main photo is deleted from storage and the new one is displayed
- [ ] Camera upload works on iPad (or in DevTools with device emulation)
- [ ] LocaleSwitcher toggles en/cn/thai; enums (Eyes, Hair, etc.) update their display labels
- [ ] Logout clears the token and redirects to `/login`
- [ ] PWA: in the Chrome address bar the install icon is available; installs and opens as a standalone app

## Step 3: Run unit tests

```bash
cd web && npm test
```

Expected: all unit tests green (25 pass).

## Step 4: Commit fixes if any

If browser testing reveals regressions, fix them and commit before marking the phase complete.

---

## Definition of Done

- [ ] `cd web && npm test` — green
- [ ] `docker compose up -d --build` — raises 4 services (auth / cards / photos / web)
- [ ] All screens/features from the spec implemented:
  - [x] `/login` (form + 401 → red error message)
  - [x] `/` catalogue: header + search + filter pills (horizontal scroll) + Reset + 2-column grid
  - [x] List card with layout from spec
  - [x] Modal via `?donor=` (sticky left + 8 sections right)
  - [x] View ↔ Edit toggle (no auto-save)
  - [x] FAB → donor creation
  - [x] Photo upload via `<input capture>` for iPad camera
  - [x] Main-photo replace flow with cleanup on save
  - [x] PWA with installable manifest
- [ ] Localisation: en/cn/thai dictionaries for enum fields, switcher in header
- [ ] URL is the source of truth for filters and open modal (back-button works)
- [ ] 401 from any API → redirect to `/login`
- [ ] All API calls include `Authorization: Bearer <jwt>`
