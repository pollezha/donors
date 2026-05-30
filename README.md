# Donors

Личный SPA-каталог доноров. Backend: ASP.NET Core 8 микросервисы. Frontend: Vue 3 (см. далее в планах).

## Локальный запуск (auth + cards + photos)

1. Создай файл `.env.local` в корне репо (он в `.gitignore`, не закоммитится) с такими переменными:

   | Переменная | Что | Пример |
   |---|---|---|
   | `Jwt__SigningKey` | Секрет подписи JWT, **≥ 32 байт** случайных данных. Один и тот же для всех трёх сервисов | `openssl rand -base64 32` |
   | `Admin__Login` | Логин админа (только `auth`) | `admin` |
   | `Admin__PasswordHash` | bcrypt-хеш пароля (см. ниже, только `auth`) | `$2a$12$...` |
   | `Airtable__ApiKey` | Personal Access Token Airtable (`cards`/`photos`) | `pat...` |
   | `Airtable__BaseId` | ID базы Airtable (`cards`/`photos`) | `app...` |
   | `Airtable__PhotoFieldId` | ID поля-вложения на таблице Photos (`photos`, нужен для `content.airtable.com`) | `fld...` |

   Все переменные читаются из `.env.local` через `env_file` в `docker-compose.yml` (формат `raw` — имена в ASP.NET-нотации с `__`). Имена таблиц/URL Airtable заданы дефолтами прямо в compose (`Airtable__DonorsTable=Donors`, `Airtable__PhotosTable=Photos`); переопредели их в `environment:` при необходимости.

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

## Локальная разработка на Postgres (без расхода лимитов Airtable)

`cards` умеет работать с локальным Postgres вместо Airtable — карточки доноров не
тратят квоту Airtable API. Фото (`photos`) всегда на Airtable.

1. `cp docker-compose.override.yml.example docker-compose.override.yml`
   (override уже содержит контейнер `postgres` и переключает `cards` на него:
   `Storage__Provider=Postgres` + `ConnectionStrings__Donors`).
2. `docker compose up -d` — поднимется `postgres`; `cards` на старте применит EF-миграции
   и создаст таблицу `donors` автоматически.
3. Проверка: `curl http://localhost:8082/health` → `"ok"`; CRUD по `/api/cards` идёт в Postgres.

Переключатель: `Storage:Provider` = `Postgres` (dev) или `Airtable` (prod, по умолчанию).
Прод-`docker-compose.yml` остаётся на Airtable — Postgres-контейнера там нет.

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
