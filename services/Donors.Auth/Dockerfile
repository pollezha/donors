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
ENV ASPNETCORE_URLS=http://+:8081
EXPOSE 8081
ENTRYPOINT ["dotnet", "Donors.Auth.dll"]
