# syntax=docker/dockerfile:1.6
ARG DOTNET_VERSION=8.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
WORKDIR /src

COPY *.sln ./
COPY Directory.Build.props ./
COPY global.json ./
COPY src/Catalog.Api/*.csproj           src/Catalog.Api/
COPY src/Catalog.Application/*.csproj   src/Catalog.Application/
COPY src/Catalog.Domain/*.csproj        src/Catalog.Domain/
COPY src/Catalog.Helpers/*.csproj       src/Catalog.Helpers/
COPY src/Catalog.Infrastructure/*.csproj src/Catalog.Infrastructure/
COPY src/Catalog.Shared/*.csproj        src/Catalog.Shared/
COPY src/Catalog.Web/*.csproj           src/Catalog.Web/
COPY tests/Catalog.UnitTests/*.csproj   tests/Catalog.UnitTests/

RUN dotnet restore src/Catalog.Web/Catalog.Web.csproj

COPY . .
RUN dotnet publish src/Catalog.Web/Catalog.Web.csproj \
    -c Release -o /app/publish \
    --no-restore --no-self-contained

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS runtime
WORKDIR /app

# Run as the non-root 'app' user that ships with the .NET 8 runtime image
# (UID/GID 1000). Don't recreate it — groupadd/useradd would fail (exit 9).
USER app

COPY --from=build --chown=app:app /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Catalog.Web.dll"]
