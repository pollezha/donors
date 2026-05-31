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
ENV ASPNETCORE_URLS=http://+:8083
EXPOSE 8083
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD wget -qO- http://localhost:8083/health || exit 1
USER $APP_UID
ENTRYPOINT ["dotnet", "Donors.Photos.dll"]
