# syntax=docker/dockerfile:1.6
# Build context = repo root, so paths look like src/Catalog.Api/...

ARG DOTNET_VERSION=8.0

# ── Build stage ─────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
WORKDIR /src

# Copy csproj files first for better layer caching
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

RUN dotnet restore src/Catalog.Api/Catalog.Api.csproj

# Copy the rest and publish
COPY . .
RUN dotnet publish src/Catalog.Api/Catalog.Api.csproj \
    -c Release -o /app/publish \
    --no-restore --no-self-contained

# ── Runtime stage ──────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS runtime
WORKDIR /app

# Run as the non-root 'app' user that ships with the .NET 8 runtime image
# (UID/GID 1000). Don't recreate it — groupadd/useradd would fail (exit 9).
USER app

COPY --from=build --chown=app:app /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
    CMD wget -qO- http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Catalog.Api.dll"]
