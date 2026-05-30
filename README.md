# Donors

Личный SPA-каталог доноров. Backend: ASP.NET Core 8 микросервисы. Frontend: Vue 3 (см. далее в планах).

## Локальный запуск (текущий этап — только auth)

1. Создай файл `.env.local` в корне репо (он в `.gitignore`, не закоммитится) с такими переменными:

   | Переменная | Что | Пример |
   |---|---|---|
   | `Jwt__SigningKey` | Секрет подписи JWT, **≥ 32 байт** случайных данных | `openssl rand -base64 32` |
   | `Admin__Login` | Логин админа | `admin` |
   | `Admin__PasswordHash` | bcrypt-хеш пароля (см. ниже) | `$2a$12$...` |

   Также (на будущее, для следующих сервисов): `AIRTABLE_API_KEY`, `AIRTABLE_BASE_ID`.

2. Опционально для локальной разработки скопируй `docker-compose.override.yml.example` → `docker-compose.override.yml` (тоже gitignored), чтобы переключить контейнер в `ASPNETCORE_ENVIRONMENT=Development`.

3. Запусти стек:

   ```bash
   docker compose up -d
   curl http://localhost:8081/health    # → "ok"

   # Логин
   curl -sX POST http://localhost:8081/api/auth/login \
     -H "Content-Type: application/json" \
     -d '{"login":"admin","password":"your-real-password"}'
   ```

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
