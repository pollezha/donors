# Donors

Личный SPA-каталог доноров. Backend: ASP.NET Core 8 микросервисы. Frontend: Vue 3 (см. далее в планах).

## Локальный запуск (текущий этап — только auth)

```bash
cp .env.local.example .env.local
# отредактируй .env.local
docker compose up -d
curl http://localhost:8081/health    # → "ok"

# Логин
curl -sX POST http://localhost:8081/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"login":"admin","password":"correcthorsebatterystaple"}'
```

## Запуск тестов

```bash
dotnet test
```

## Сгенерировать bcrypt-хеш пароля

```bash
docker run --rm httpd:2.4-alpine htpasswd -bnBC 12 "" 'your-real-password' | tr -d ':\n'
```

Скопируй полученную строку (`$2a$12$...`) в `Admin__PasswordHash` в `.env.local`.

## Безопасность

Сервис слушает HTTP на 8081 — без TLS. Не выставляй порт публично напрямую: поставь обратный прокси (Caddy / nginx / Cloudflare), который терминирует HTTPS перед `donors-auth`. Также не оставляй `ASPNETCORE_ENVIRONMENT=Development` в проде — `docker-compose.yml` стартует в `Production`, для локалки используй `docker-compose.override.yml` (см. `.example`).
