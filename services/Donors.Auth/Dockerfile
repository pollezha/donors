# syntax=docker/dockerfile:1.6
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY services/Donors.Shared/ services/Donors.Shared/
COPY services/Donors.Auth/   services/Donors.Auth/
RUN dotnet restore services/Donors.Auth/Donors.Auth.csproj
RUN dotnet publish services/Donors.Auth/Donors.Auth.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /out .
# curl: for the HEALTHCHECK (the base image ships neither wget nor curl).
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
ENV ASPNETCORE_URLS=http://+:8081
EXPOSE 8081
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -fsS http://localhost:8081/health || exit 1
USER $APP_UID
ENTRYPOINT ["dotnet", "Donors.Auth.dll"]
