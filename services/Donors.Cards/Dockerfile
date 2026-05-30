# syntax=docker/dockerfile:1.6
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY services/Donors.Shared/          services/Donors.Shared/
COPY services/Donors.Storage.Postgres/ services/Donors.Storage.Postgres/
COPY services/Donors.Cards/           services/Donors.Cards/
RUN dotnet restore services/Donors.Cards/Donors.Cards.csproj
RUN dotnet publish services/Donors.Cards/Donors.Cards.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_URLS=http://+:8082
EXPOSE 8082
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD wget -qO- http://localhost:8082/health || exit 1
USER $APP_UID
ENTRYPOINT ["dotnet", "Donors.Cards.dll"]
