# Donors — план проекта

SPA-каталог доноров для репродукции. Один пользователь, фото в карточках, развёрнуто в интернете. Контекст восстановлен из брейнсторм-сессии до момента, где обсудили разделы 1–4 из 6.

## Цель и пользователи

- Личный каталог доноров (спермы и яйцеклеток в одной базе, тип — поле в карточке).
- Один пользователь (вы). Логин + пароль.
- Развёрнуто в интернете (доступ с любого устройства), деплой откладывается, но архитектура готова под него.
- Источник данных сейчас — Airtable. В будущем — миграция на Postgres без переписывания сервисов (repository pattern).
- CSV из Airtable нужен **как референс по структуре полей** для проектирования модели. Импорта в приложении не будет.

## Стек

- **Фронт:** Vue 3 + TypeScript + Vite
- **Бэк:** ASP.NET Core (C# .NET)
- **Хранилище:** Airtable (через бэкенд), задел на Postgres
- **Деплой:** Docker + docker-compose, GitHub Actions → GHCR
- **Шлюз:** nginx (отказались от отдельного YARP-gateway ради простоты)

## Архитектура (микросервисы с общей БД)

Решено в пользу распределённой системы: при падении Auth уже залогиненные сессии работают, при падении Photos карточки редактируются без фото. JWT валидируется каждым сервисом независимо общим подписным ключом.

```
Браузер (Vue 3)
       │
       ▼
┌─────────────────┐
│   web (nginx)   │  отдаёт SPA, роутит /api/auth /api/cards /api/photos
└──────┬──────────┘
       │  внутренняя docker-сеть
       ├──────────────┬──────────────┐
       ▼              ▼              ▼
   ┌────────┐    ┌─────────┐    ┌────────┐
   │  Auth  │    │  Cards  │    │ Photos │
   │  :8081 │    │  :8082  │    │  :8083 │
   └────────┘    └────┬────┘    └───┬────┘
                      │              │
                      ▼              ▼
                 ┌──────────────────────┐
                 │  Airtable (общая БД) │
                 │  Donors / Photos     │
                 └──────────────────────┘
```

### Структура репозитория

```
donors/
├── docker-compose.yml
├── docker-compose.prod.yml
├── web/                          ← Vue 3 SPA
│   ├── src/
│   ├── nginx.conf                ← роуты /api/auth /api/cards /api/photos
│   └── Dockerfile
└── services/
    ├── Donors.Auth/              ← логин, выдача JWT (БД не нужна)
    │   ├── Donors.Auth.csproj
    │   └── Dockerfile
    ├── Donors.Cards/             ← CRUD карточек (таблица Donors)
    │   ├── Donors.Cards.csproj
    │   └── Dockerfile
    ├── Donors.Photos/            ← загрузка/отдача фото (таблица Photos)
    │   ├── Donors.Photos.csproj
    │   └── Dockerfile
    └── Donors.Shared/            ← Storage + Auth + Contracts
        ├── Storage/              ← IDonorRepository, IPhotoRepository, Airtable-клиент
        ├── Auth/                 ← JWT-валидация
        └── Contracts/            ← общие DTO, форматы ошибок
```

**Принцип:** `Donors.Shared.Storage` — единственное место, знающее про Airtable. Замена на Postgres = поменять реализацию репозиториев. Контроллеры и сервисы не трогаются.

**Trade-off (зафиксированный):** это «shared database microservices» — настоящие микросервисы изолировали бы БД. Для одного разработчика и одного пользователя это намеренный компромисс: одна миграция, один connection string, никаких распределённых транзакций.

## Модель данных

### Donor (таблица `Donors` в Airtable) — финальный набор (24 поля)

Зеркалирует CSV из Airtable, derived/translation-поля выкинуты (см. «Локализация» и «Выводы для модели данных»).

| Поле | Тип | Источник в CSV | Заметка |
|---|---|---|---|
| `Id` | string | record ID | системное |
| `ExternalId` | int | `ID` | для совместимости с Airtable |
| `Name` | string | `NAME` | имя/код донора |
| `DonorType` | enum `Sperm` \| `Egg` | **новое поле** | ключевой фильтр, явный enum |
| `Gender` | enum-key | `GENDER` | `Male` \| `Female` |
| `Age` | int | `Age:` | точный возраст (не пересчитывается, BirthDate не хранится) |
| `AgeGroup` | string | `AGE` | бакет (`18-24`...), хранится как есть в CSV |
| `Height` | int | `Height:` | в см |
| `HeightGroup` | string | `HEIGHT` | бакет (`180+`), хранится как есть в CSV |
| `Blood` | enum-key | `BLOOD` | `A(2)+` и т.п. |
| `Eyes` | enum-key | `EYES` | `Green` / `Blue` / ... |
| `Hair` | enum-key | `HAIR` | `Blonde` / `Brunette` / ... |
| `Passport` | enum-key | `PASSPORT` | гражданство |
| `Location` | string | `LOCATION` | текущая локация (страна/город) |
| `MoreInformation` | text | `More information` | свободный текст, хранится «как пришло» (язык не фиксирован) |
| `Analysis` | text | `Analysis` | медицинские анализы (для egg) |
| `AMH` | string | `AMH` | для egg-доноров |
| `Eggs` | string | `Eggs` | количество / ссылки |
| `Tags` | string[] | `Tag` | теги |
| `Price` | string | `Прайс` | стоимость |
| `Source` | string (ru) | `Источник` | где найден донор |
| `Contacts` | string (ru) | `Контакты` | контакты донора/представителя |
| `Notes` | string (ru) | `Notes` | служебные заметки |
| `OwnerNotes` | string (ru) | `Мои заметки` | личные заметки владельца |
| `VideoUrl` | string | `Video` | видео-визитка |
| `PhotoIds` | string[] | linked → `Photos` | массив фото-связей |
| `CreatedAt`, `UpdatedAt` | datetime | системные | |

**Заполнение `AgeGroup` / `HeightGroup`:** хранится как обычная колонка (не computed), заполняется руками в UI/импорте — Airtable не поддерживает GENERATED-колонки в виде stored values для нашей нормализованной схемы. При миграции на Postgres можно превратить в `GENERATED ALWAYS AS`.

### Photo (таблица `Photos` в Airtable)

- `Id` — Airtable record ID
- `Url` — Airtable attachment с URL изображения
- `Category` — enum `Main` \| `Gallery` \| `Childhood` (задел: CSV делил фото на 3 поля, UI пока показывает только одно)
- `OrderIndex` — порядок отображения (для drag&drop в будущем)
- `CreatedAt`

## Локализация

**Решение:** мультиязычность только для enum-полей через frontend-i18n. Свободный текст — одна колонка.

- **Enum-поля** (`Gender`, `Eyes`, `Hair`, `Blood`, `Passport`) — в БД хранится канонический ключ (`Green`), на фронте словари `i18n/en.json` / `i18n/cn.json` / `i18n/thai.json` подставляют локализованную строку.
- **Свободный текст** `MoreInformation` — одна колонка, хранится «как пришло» (язык не фиксирован, может быть EN/RU/CN/Thai в зависимости от источника). На фронте не переводится.
- **Производные карточки** (`Карточка`, `Детали` в CSV — на трёх языках) — не хранятся, генерируются на фронте из enum-перевода + остальных полей.
- **Личные поля владельца** (`Notes`, `Источник`, `Контакты`, `Мои заметки`) — одна колонка на русском, не переводятся (это для владельца каталога, не для клиентов).
- **Русский** добавлять как 4-й язык переводов **не нужно** — словари только en/cn/thai (как было в CSV).

### Поток фото — оркестрирует фронт (без зависимости Cards↔Photos)

- **Загрузка:** `POST /api/photos` (файл) → получить `photoId` → `PUT /api/cards/{id}` с обновлённым `PhotoIds`.
- **Удаление:** `PUT /api/cards/{id}` с урезанным `PhotoIds` → `DELETE /api/photos/{photoId}`.

## API-контракты

```
POST   /api/auth/login              { login, password } → { token, expiresAt }

GET    /api/cards                   ?search=&type=&sortBy=&order=&page=&pageSize=
GET    /api/cards/{id}
POST   /api/cards                   { donorType, ...fields }
PUT    /api/cards/{id}              { ...fields, photoIds? }
DELETE /api/cards/{id}

GET    /api/photos?donorId={id}     → метаданные
POST   /api/photos                  multipart/form-data: file
GET    /api/photos/{id}/content     → бинарь, проксируется из Airtable
DELETE /api/photos/{id}
```

## Авторизация (JWT)

- **Где что лежит:**
  - `Donors.Auth` (env): `ADMIN_LOGIN`, `ADMIN_PASSWORD_HASH` (bcrypt cost 12), `JWT_SIGNING_KEY`
  - `Donors.Cards`, `Donors.Photos` (env): тот же `JWT_SIGNING_KEY` для независимой валидации
  - Браузер: JWT в `localStorage`, заголовок `Authorization: Bearer <token>` ко всем `/api/*` кроме `/login`
- **TTL:** 7 дней. Refresh-токенов нет (для одного пользователя избыточно).
- **При 401:** interceptor чистит `localStorage`, редирект на `/login`.
- **Падение Auth:** уже залогиненные сессии работают (stateless-валидация), новый логин невозможен пока Auth не поднимется.
- **Безопасность:** `JWT_SIGNING_KEY` в `.env`, не в git. HTTPS на проде (Let's Encrypt / Cloudflare при деплое).

## Что обсуждено и принято

- [x] Раздел 1: Общая архитектура (web + 3 сервиса)
- [x] Раздел 2: Структура бэкенда (микросервисы + Shared)
- [x] Раздел 3: Модель данных (Donor с linked-field PhotoIds, отдельная Photos)
- [x] Раздел 4: Авторизация (JWT, 7 дней, bcrypt)
- [x] Раздел 5: UI (PWA + Tailwind/Reka, модалка-карточка, FAB, пиллы-фильтры) — восстановлено из сессии `74bd5545`
- [x] CSV-структура полей — извлечена из сессии `b2500627` (см. ниже)
- [x] Локализация — гибрид: enum'ы через i18n на фронте (en/cn/thai), `MoreInformation` — одна колонка «как пришло», личные заметки — русский
- [x] Финальный набор полей `Donor` — 24 колонки, зеркалирует CSV без derived/translation полей
- [x] Хвосты Раздела 5 — layout карточки (2 в ряд, фото 4:3, имя/возраст оверлеем, флаг top-left, цена в подвале), модалка (sticky-фото + 8 секций), фильтры (10 пиллов в скролл-ряду + Reset), без AMH-бейджа на фото
- [x] Раздел 6 — деплой/CI: тестим локально на docker-compose, prod = VPS через override-файл, GHCR + GitHub Actions, HTTPS через Cloudflare Tunnel

**Все 6 разделов и все хвосты закрыты. Брейнсторм завершён.**

## Открытый вопрос (закрыт)

~~Раздел 4 (авторизация) был представлен последним — в стенограмме видно `«да так пойдет»`, но из-за обрыва неясно, относилось ли это именно к разделу 4. Подтвердить в начале новой сессии.~~ — **подтверждено явно в текущей сессии.**

## UI (Раздел 5)

Восстановлено из сессии `74bd5545-9604-45f3-b0d2-21c76f8ca90d.jsonl`.

### Платформа

- **PWA + адаптивный веб** (вариант B). `manifest.json` + service worker, иконка на главный экран iPad.
- Основное устройство ввода — **iPad**. Цитата: *«Заполнение скорей всего будет происходить с айпада»*.
- Камера на iPad — через `<input type="file" capture="environment">` (нативный пикер, без отдельного нативного приложения).

### Стек UI

- **Tailwind CSS** + headless-компоненты **Reka UI** (вариант A). Цель — точно воспроизвести минималистичный референс, который пользователь приложил картинкой.

### Структура экранов и навигация

- Роуты: `/login`, `/` (каталог).
- **Карточка донора — модалка**, не отдельный роут. Открывается через query-параметр `?donor={id}` — это даёт работающую кнопку «назад» и расшариваемые ссылки.
- Режим модалки — **view ↔ Edit toggle** (вариант A). Пользователь явно жмёт Edit, никакого автосохранения. Цитата на вопрос про автосохранение: *«А»* (= вариант A, без автосейва).
- **Создание донора — FAB** (Floating Action Button) в правом нижнем углу. Изменено по ходу обсуждения с варианта «+Add Donor в шапке» на плавающую кнопку.

### Фильтры и список

- **Фильтры — пиллы с горизонтальным скроллом в одну строку** (вариант A с уточнением). Цитата: *«давай А, но со скроллом этих пиллов»*.
- Сетка карточек: **2 в ряд на desktop** (пересмотрено в текущей сессии — изначально планировалось 4). Адаптив:
  - 1 колонка — телефон
  - 2 — iPad / desktop

### Карточка в каталоге (layout)

**Структура:**
- **Фото 4:3** сверху во всю ширину карточки. Градиент снизу (transparent → rgba(0,0,0,0.7)).
- **Бейдж национальности** (🇷🇺 RU) — top-left угол фото, на полупрозрачном фоне с blur.
- **Имя + пол + возраст** (`NIKITA · ♂ · 24`) — оверлеем поверх градиента, bottom-left/right фото.
- **Pills физики** под фото: `Height` / `Blood` / `Eyes` / `Hair` — 4 серые pills.
- **Подвал** (отделён `border-top`): локация (`📍 Vietnam`) слева, **цена** (`$ 5,000`) справа bold-зелёным.

**Что НЕ выносим в карточку списка** (есть в модели, но показывается только в модалке): `MoreInformation`, `Analysis`, `AMH`, `Eggs`, `Tags`, `Source`, `Contacts`, `Notes`, `OwnerNotes`, `VideoUrl`, `ExternalId`, `AgeGroup`, `HeightGroup`.

### Модалка донора (детальная карточка)

Открывается через `?donor={id}`, **view ↔ Edit toggle** (кнопка `Edit` в правом верхнем углу), `view` по умолчанию.

**Layout:** 2 колонки на desktop / iPad landscape, 1 колонка на iPad portrait / телефон.

**Левая колонка (sticky на скролле, 320px):**
- Главное фото 3:4 с теми же оверлеями что в карточке списка (бейдж национальности top-left, имя+пол+возраст bottom-overlay)
- Сетка 2×2 быстрых статов: `Type` (Sperm/Egg), `Age group`, `Height group`, `Ext ID`
- Блок цены крупным шрифтом, зелёным

**Правая колонка (скроллится), порядок секций:**
1. **Internal** — `Источник`, `Контакты`, `Notes`, `Мои заметки` (главное для владельца, поэтому первое)
2. **Physical** — `Height`, `Blood`, `Eyes`, `Hair`, `Passport`, `Location`
3. **Medical** (egg donors) — `AMH`, `Eggs`, `Analysis` (приглушено `opacity: 0.5` для sperm-доноров)
4. **Tags** — список тегов как pills с контурной обводкой
5. **More information** — свободный текст в серой плашке
6. **Video** — встроенный плеер / превью видео-визитки
7. **Gallery** — миниатюры 4-в-ряд, клик → lightbox
8. **Childhood / Family** — миниатюры 4-в-ряд

**Edit-режим:** все `field-value` превращаются в input/textarea/select, `Edit` → `Save` / `Cancel`. Без автосейва — явное подтверждение.

**Секции с пустыми/отсутствующими данными** (например, `Medical` у sperm-донора, пустая `Gallery`) — в view-режиме приглушаются `opacity: 0.5` или скрываются полностью; в edit-режиме всегда видны (чтобы можно было заполнить).

### Фильтры над каталогом

**Один горизонтальный скролл-ряд пиллов** (без выпадающей панели «More filters»). Если не влезает по ширине — скроллится горизонтально.

**Порядок пиллов слева направо:**
1. `DonorType` (Sperm/Egg) — самый фундаментальный
2. `Age` (бакеты `AgeGroup`)
3. `Height` (бакеты `HeightGroup`)
4. `Blood`
5. `Eyes`
6. `Hair`
7. `Passport` (национальность)
8. `Location` (где сейчас)
9. `Tags`
10. `Price` (диапазон)
11. **`✕ Reset all`** — последним в ряду, появляется только когда есть активные фильтры

**Поведение пилюли:** клик → popover-checkbox с multi-select значениями. Активная пилюля — чёрная с белым счётчиком выбранных значений. Для категорий с большим словарём (`Eyes`/`Hair`/`Passport`/`Location`) — внутри popover поиск.

**Поиск по имени** — отдельный input в правом верхнем углу (рядом с заголовком «Donors»), не часть скролл-ряда (search ≠ filter).

### Бейджи на фото

- **Top-left:** бейдж национальности (`🇷🇺 RU`) — всегда, если `Passport` заполнен.
- **Top-right:** **пусто.** AMH-бейджа для egg-доноров **не делаем** — карточка остаётся минималистичной. AMH виден только в модалке и через фильтр.

### Empty / loading states

- Skeleton-карточки при загрузке списка.
- Illustration для пустого каталога (нет ни одного донора).
- Кнопка **«Reset all»** в результатах фильтра, когда фильтры дали пустой набор.

### Фото на карточке списка — одно

- **В UI на донора отображается одно фото** (главное, `Category=Main`). Это явное решение из прошлой сессии, в модалке показываем все категории.
- Модель данных при этом остаётся с массивом `PhotoIds` — задел на расширение в будущем.
- При замене главного фото: `POST /api/photos` → `PUT /api/cards/{id}` с обновлённым `PhotoIds` → `DELETE /api/photos/{oldId}` (если был).

## Деплой и CI/CD (Раздел 6)

**Стратегия:** сейчас тестируем локально на `docker-compose`, в идеале — VPS. Dev и prod различаются только override-файлом, чтобы не плодить расхождений.

### Локальный dev — `docker-compose.yml`

4 сервиса: `web` (nginx + Vue dev-server с HMR), `auth`, `cards`, `photos` (каждый — `dotnet watch run`). Все с bind-mount исходников — изменения подхватываются без пересборки контейнеров. Открывается на `http://localhost:5173`.

`.env.local` (gitignored): `AIRTABLE_API_KEY`, `JWT_SIGNING_KEY`, `ADMIN_LOGIN`, `ADMIN_PASSWORD_HASH`.

### Prod — `docker-compose.prod.yml` (override)

- `image:` вместо `build:` — тянет готовые из `ghcr.io/<you>/donors-{auth|cards|photos|web}:latest`
- `command:` убирается (`dotnet watch` снимается — запуск из Dockerfile)
- Bind-mounts убираются
- `web` отдаёт собранный SPA + проксирует `/api/*`
- `restart: unless-stopped` на всех сервисах

**Запуск на VPS:**
```bash
docker compose -f docker-compose.yml -f docker-compose.prod.yml pull
docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d
```

### CI/CD — GitHub Actions

**`build.yml`** на `push to main`:
- Матрица: 3 dotnet-сервиса + Vue-build
- Каждый: `docker build` → `docker push ghcr.io/<you>/donors-{service}:latest` + `:sha-<commit>`

**`deploy.yml`** (опционально на старте — можно вручную):
- `appleboy/ssh-action` → SSH на VPS → `docker compose pull && up -d`

### HTTPS + домен

**Cloudflare Tunnel** (бесплатно, без открытия 443 наружу, без certbot). Альтернатива — `nginx-proxy + acme-companion` с Let's Encrypt, но Tunnel проще.

### Секреты

- `.env.local` — gitignored, dev
- `.env` на VPS — копируется при инициальной настройке (rw root). Через CI **не передаётся** — runner не должен видеть prod-секреты.
- GitHub Actions Secrets: только `GHCR_TOKEN` (push образов) и `SSH_KEY` (для `deploy.yml`).

### Бэкапы

Airtable как SaaS бэкапит сам. При миграции на Postgres — nightly `pg_dump` → S3/B2 в отдельный cron-контейнер.

### Мониторинг

Для MVP — никакого. Логи через `docker compose logs -f`. При необходимости — Grafana/Loki стэк отдельным compose-файлом.

## Источник восстановления

Документ собран из двух застрявших сессий в `~/.claude/projects/c--Users-Yakovka-Desktop-code-donors/`:

- `b2500627-25fb-42dd-98d7-1071511d0bab.jsonl` — основной брейнсторм (разделы 1–4) и прикреплённый CSV-экспорт.
- `74bd5545-9604-45f3-b0d2-21c76f8ca90d.jsonl` — попытка восстановить контекст, в ходе которой обсудили Раздел 5 (UI).

## Поля CSV (экспорт из Airtable)

Извлечено из прикреплённого пользователем документа в сессии `b2500627-25fb-42dd-98d7-1071511d0bab.jsonl` (строка 158, блок `type: "document"`, `media_type: text/plain`). CSV содержит **51 колонку** и хранит донорские карточки в Airtable в их «сыром» виде — с несколькими языковыми дубликатами полей (en/cn/thai) и техническими полями `fm` (formula-derived display strings).

### Все колонки (51)

1. `NAME` — имя/код донора (пример: `NIKITA`)
2. `Attachments` — основная фотография (Airtable attachment, `<имя.jpg> (<url>)`)
3. `Прайс` — стоимость (в текущей строке пусто)
4. `Notes` — служебные заметки (пусто в примере)
5. `ID` — числовой идентификатор Airtable (пример: `140`)
6. `More information` — большая анкета на английском (имя, страна, город, рост/вес, группа крови, цвет глаз/волос, образование, аллергии, татуировки, операции и т.д.)
7. `More info cn` — то же на китайском
8. `More information Thai` — то же на тайском
9. `Analysis` — медицинские анализы (для яйцеклеточных доноров; пусто у мужчины)
10. `AMH` — уровень AMH (anti-Müllerian hormone, для egg-доноров)
11. `Eggs` — количество яйцеклеток / ссылки на циклы
12. `Tag` — теги
13. `BLOOD fm` — formula-строка с группой крови (`TypeA+(II)`)
14. `BLOOD` — нормализованная группа крови (`A(2)+`)
15. `GENDER` — пол (`Male` / `Female`)
16. `Height:` — рост со строкой-приставкой (`187`)
17. `HEIGHT` — рост-категория (`180+`)
18. `EYES fm` — formula по цвету глаз (`(Color,Eyesight)Green`)
19. `EYES` — нормализованный цвет глаз (`Green`)
20. `HAIR fm` — formula по волосам/работе (комбинированное поле)
21. `HAIR` — нормализованный цвет волос (`Blonde`)
22. `Age: fm` — большая склеенная formula-анкета
23. `Age:` — точный возраст (`24`)
24. `AGE` — возрастная группа (`18-24`)
25. `LOCATION fm` — formula-локация (пусто)
26. `LOCATION` — страна/город проживания (`Vietnam`)
27. `PASSPORT fm` — formula-паспорт (`Russia`)
28. `PASSPORT` — гражданство (`Russia`)
29. `Photos` — дополнительные фото (Airtable attachments, список)
30. `Childhood / Family` — детские/семейные фото (Airtable attachments)
31. `Video` — видео-визитка
32. `Источник` — где найден донор (пример: `Тома`)
33. `Контакты` — контакты донора/представителя
34. `Карточка` — собранная короткая карточка на английском (`Height: 187 / Blood: A(2)+ / Nationality:Russia|Location:Vietnam`)
35. `Карточка cn` — то же на китайском
36. `Карточка Thai` — то же на тайском
37. `Детали` — расширенная карточка на английском (Height/Age/Blood/Nationality/Location/Eyes/Hair)
38. `Детали cn` — то же на китайском
39. `Детали thai` — то же на тайском
40. `Мои заметки` — личные заметки владельца каталога
41. `Gender cn` — пол на китайском (`男性`)
42. `Gender thai` — пол на тайском (`ชาย`)
43. `Passport sn` — гражданство на китайском (`俄罗斯`)
44. `Passport Thai` — гражданство на тайском (`รัสเซีย`)
45. `Eyescn` — цвет глаз на китайском (`绿色`)
46. `Eyes Thai` — цвет глаз на тайском (`สีเขียว`)
47. `Hair sn` — цвет волос на китайском (`金色`)
48. `Hair thai` — цвет волос на тайском (`สีบลอนด์`)
49. `Blood cn fm` — группа крови на китайском (`A型(Rh阳性）`)
50. `Location cn` — локация на китайском (`越南`)
51. `Location Thai` — локация на тайском (`เวียดนาม`)

### Пример строки (донор `NIKITA`, ID 140)

```
NAME:        NIKITA
ID:          140
GENDER:      Male
Age::        24            AGE: 18-24
HEIGHT:      180+          Height:: 187
BLOOD:       A(2)+
EYES:        Green
HAIR:        Blonde
LOCATION:    Vietnam       PASSPORT: Russia
Источник:    Тома
Карточка:    "Height: 187 / Blood: A(2)+ / Nationality:Russia|Location:Vietnam"
Детали:      "Height: 187 / Age: 24 / Blood: A(2)+ / Nationality: Russia /
              Location: Vietnam / Eyes: Green / Hair: Blonde"
More information (выдержка):
  "Name: Nikita; Home Country: Russia; Current Residing City: Vietnam (Moved);
   Can you travel to another country?: Yes; Birth Date: 27.05.2002 (24 y.o.);
   Height: 187; Blood Type: A+ (II); Eyes: Green; Hair Color: Natural Blonde;
   Hair Type: Straight; Job: Web Designer; Education: Ural Institute of Humanities,
   Bachelor's in Design; Hobbies: Art & graphic design, gym, tennis, padel, hockey;
   Allergies: No; Plastic surgery: No; Tattoo: Yes (small, right hand)"
Attachments / Photos / Childhood-Family: ссылки v5.airtableusercontent.com/...
```

### Выводы для модели данных

- Поля `*_fm` — derived formulas, в новой БД не нужны (генерируются на лету).
- Поля `cn` / `thai` / `sn` — переводы. **Решено:** не дублируем в БД, кладём в `i18n/{en,cn,thai}.json` на фронте (см. раздел «Локализация»).
- Карточка делится на «сырой» текст (`More information`) и нормализованные поля (`GENDER`, `BLOOD`, `EYES`, `HAIR`, `LOCATION`, `PASSPORT`, `Age:`, `HEIGHT`). Для UI-фильтров используем нормализованные.
- `DonorType` (Sperm/Egg) явно не выделен — определяется косвенно по `GENDER` и наличию `AMH` / `Eggs`. В новой модели вводим явный enum (как и было решено в разделе «Модель данных»).
- Фото-поля разделены на 3 группы: `Attachments` (главное), `Photos` (галерея), `Childhood / Family` (детские/семейные). В нашей модели `Photos` — единая таблица с полем `Category`.
