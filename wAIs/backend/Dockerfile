# syntax=docker/dockerfile:1.7
# Multi-stage production build for the API.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore (cached layer if csproj/props don't change)
COPY *.sln Directory.Build.props Directory.Packages.props global.json ./
COPY src/Bootstrapper/WAIs.Api/WAIs.Api.csproj src/Bootstrapper/WAIs.Api/
COPY src/Shared/WAIs.Shared.Abstractions/WAIs.Shared.Abstractions.csproj src/Shared/WAIs.Shared.Abstractions/
COPY src/Shared/WAIs.Shared.Infrastructure/WAIs.Shared.Infrastructure.csproj src/Shared/WAIs.Shared.Infrastructure/
COPY src/Modules/Identity/WAIs.Modules.Identity/WAIs.Modules.Identity.csproj src/Modules/Identity/WAIs.Modules.Identity/
COPY src/Modules/Catalog/WAIs.Modules.Catalog/WAIs.Modules.Catalog.csproj src/Modules/Catalog/WAIs.Modules.Catalog/
COPY src/Modules/Sales/WAIs.Modules.Sales/WAIs.Modules.Sales.csproj src/Modules/Sales/WAIs.Modules.Sales/
COPY tests/WAIs.UnitTests/WAIs.UnitTests.csproj tests/WAIs.UnitTests/
COPY tests/WAIs.IntegrationTests/WAIs.IntegrationTests.csproj tests/WAIs.IntegrationTests/
RUN dotnet restore src/Bootstrapper/WAIs.Api/WAIs.Api.csproj

# Build + publish
COPY . .
RUN dotnet publish src/Bootstrapper/WAIs.Api/WAIs.Api.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WAIs.Api.dll"]
