# Donors

Личный SPA-каталог доноров. Backend: ASP.NET Core 8 микросервисы. Frontend: Vue 3 (см. далее в планах).

## Локальный запуск (auth + cards + photos)

1. Создай файл `.env.local` в корне репо (он в `.gitignore`, не закоммитится) с такими переменными:

   **Обязательные (стандартный стек — Postgres):**

   | Переменная | Что | Пример |
   |---|---|---|
   | `Jwt__SigningKey` | Секрет подписи JWT, **≥ 32 байт** случайных данных. Один и тот же для всех трёх сервисов | `openssl rand -base64 32` |
   | `Admin__Login` | Логин админа (только `auth`) | `admin` |
   | `Admin__PasswordHash` | bcrypt-хеш пароля (см. ниже, только `auth`) | `$2a$12$...` |

   **Airtable (опционально — только при `Storage:Provider=Airtable`):**

   | Переменная | Что | Пример |
   |---|---|---|
   | `Airtable__ApiKey` | Personal Access Token Airtable (`cards`/`photos`); только при `Storage:Provider=Airtable` | `pat...` |
   | `Airtable__BaseId` | ID базы Airtable (`cards`/`photos`); только при `Storage:Provider=Airtable` | `app...` |
   | `Airtable__PhotoFieldId` | ID поля-вложения на таблице Photos (`photos`); только при `Storage:Provider=Airtable` | `fld...` |

   Все переменные выше читаются из `.env.local` через `env_file` в `docker-compose.yml` (формат `raw` — имена в ASP.NET-нотации с `__`).

2. Опционально для локальной разработки скопируй `docker-compose.override.yml.example` → `docker-compose.override.yml` (тоже gitignored), чтобы переключить контейнер в `ASPNETCORE_ENVIRONMENT=Development`.

3. Запусти стек:

   ```bash
   docker compose up -d
   curl http://localhost:8081/health    # auth   → "ok"
   curl http://localhost:8082/health    # cards  → "ok"
   curl http://localhost:8083/health    # photos → "ok"

   # Логин (выдаёт JWT, который принимают cards и photos)
   curl -sX POST http://localhost:8081/api/auth/login \
     -H "Content-Type: application/json" \
     -d '{"login":"admin","password":"your-real-password"}'
   ```

   Карточки и фото за JWT: `GET/POST/PUT/DELETE http://localhost:8082/api/cards`,
   `GET/POST/DELETE http://localhost:8083/api/photos` (+ `GET /api/photos/{id}/content`).
   Передавай `Authorization: Bearer <token>` из ответа логина.

## Хранилище: Postgres по умолчанию (Airtable — опция)

По умолчанию `cards` и `photos` работают на **Postgres** (карточки) + **локальном blob-хранилище** (фото в папке). Это дефолт в `docker-compose.yml`.

- `docker compose up -d` поднимает `postgres`, `auth`, `cards`, `photos`. На старте `cards`/`photos` применяют EF-миграции (создают таблицы `donors`/`photos`). Фото сохраняются в том `donors-photos` (`/data/photos` в контейнере).
- Проверка: `curl http://localhost:8082/health` и `:8083/health` → `"ok"`. Фото доступны через прокси `GET /api/photos/{id}/content`.
- `.env.local` должен содержать `Jwt__SigningKey` (≥32 байт) и для auth — `Admin__Login`/`Admin__PasswordHash`.
- **`POSTGRES_PASSWORD`** — пароль Postgres. Docker Compose подставляет `${POSTGRES_PASSWORD}` в `docker-compose.yml` из переменных окружения оболочки или файла `.env` в корне репо (это стандартный механизм интерполяции Compose; **не** из `.env.local`, который передаётся только внутрь контейнеров через `env_file`). Задай перед запуском: экспортируй переменную (`export POSTGRES_PASSWORD=...` / `$env:POSTGRES_PASSWORD=...`) или создай файл `.env` в корне репо (он в `.gitignore`) со строкой `POSTGRES_PASSWORD=<пароль>`. Без этой переменной `docker compose up` упадёт с понятной ошибкой.

**Строка подключения к Postgres (dev vs prod):**
- Для локальной разработки скопируй `appsettings.Development.json.example` → `appsettings.Development.json` в нужном проекте и впиши пароль (файл в `.gitignore`, в репозиторий не попадает).
- В проде строка подключения берётся из переменной окружения `ConnectionStrings__Donors` (её задаёт docker-compose).
- `appsettings.Development.json` есть в `Donors.Storage.Postgres` (для `dotnet ef`), `Donors.Cards`, `Donors.Photos`.

**Переключатели:**
- `Storage:Provider` = `Postgres` (дефолт) | `Airtable` (нужны `Airtable__ApiKey`/`BaseId`/`PhotoFieldId` в `.env.local`).
- `Storage:Blob:Provider` = `Local` (дефолт, папка `Storage:Blob:LocalPath`) | `S3` (пока не реализован — готовый шов).

Если порт `5432` занят, поменяй маппинг порта у сервиса `postgres` в `docker-compose.yml`.

## Запуск тестов

```bash
dotnet test
```

## Pre-commit hook (защита от случайной утечки секретов)

В репо есть `hooks/pre-commit`, который перед каждым коммитом сканирует staged-изменения через [gitleaks](https://github.com/gitleaks/gitleaks). После клона активируй его один раз:

```bash
# 1. Установить gitleaks (один из вариантов)
winget install gitleaks.gitleaks          # Windows
brew install gitleaks                     # macOS
# Linux: см. github.com/gitleaks/gitleaks/releases

# 2. Указать git, что hooks/ — наша папка с hook'ами (per clone)
git config core.hooksPath hooks
```

Хук блокирует commit, если в staged-файлах найден приватный ключ, AWS/GCP/GitHub-токен и т.п. Если gitleaks не установлен, есть fallback на Docker (`zricethezav/gitleaks:v8.30.1`, образ запускается в read-only sandbox без сети). Если **ни gitleaks, ни Docker** нет — хук **блокирует commit** (fail-closed); чтобы временно пропустить:

```bash
ALLOW_MISSING_GITLEAKS=1 git commit -m "..."   # одноразовый opt-out
git commit --no-verify -m "..."                 # отключить ВСЕ pre-commit хуки
```

## Сгенерировать bcrypt-хеш пароля

```bash
docker run --rm httpd:2.4-alpine htpasswd -bnBC 12 "" 'your-real-password' | tr -d ':\n'
```

Скопируй полученную строку (`$2a$12$...`) в `Admin__PasswordHash` в `.env.local`.

## Безопасность

Сервис слушает HTTP на 8081 — без TLS. Не выставляй порт публично напрямую: поставь обратный прокси (Caddy / nginx / Cloudflare), который терминирует HTTPS перед `donors-auth`. Также не оставляй `ASPNETCORE_ENVIRONMENT=Development` в проде — `docker-compose.yml` стартует в `Production`, для локалки используй `docker-compose.override.yml` (см. `.example`).
