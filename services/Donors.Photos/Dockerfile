# syntax=docker/dockerfile:1.6
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY services/Donors.Shared/          services/Donors.Shared/
COPY services/Donors.Storage.Postgres/ services/Donors.Storage.Postgres/
COPY services/Donors.Photos/          services/Donors.Photos/
RUN dotnet restore services/Donors.Photos/Donors.Photos.csproj
RUN dotnet publish services/Donors.Photos/Donors.Photos.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /out .
# curl: for the HEALTHCHECK (the base image ships neither wget nor curl).
# /data/photos: pre-create it owned by the non-root app user so the mounted named volume
# inherits app ownership on first use — otherwise photo writes fail with "permission denied".
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /data/photos \
    && chown -R $APP_UID:$APP_UID /data/photos
ENV ASPNETCORE_URLS=http://+:8083
EXPOSE 8083
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -fsS http://localhost:8083/health || exit 1
USER $APP_UID
ENTRYPOINT ["dotnet", "Donors.Photos.dll"]
