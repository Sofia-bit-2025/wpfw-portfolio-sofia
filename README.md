# Portfolio – WPFW

Mijn persoonlijke portfolio met React, ASP.NET Core, EF Core en SQL Server. Projecten en blogposts bekijken en beheren op basis van rollen.

## Benodigdheden

- [Node.js 22](https://nodejs.org/)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- EF Core tools: `dotnet tool install --global dotnet-ef --version 10.0.12`

## Eerste installatie

Start Docker Desktop. Maak een `.env` aan op basis van `.env.example` en vul een sterk wachtwoord in bij `MSSQL_SA_PASSWORD`. Behoud een bestaande `.env`.

## Lokale database starten

```bash
docker compose up -d --wait db
```

## Tabellen aanmaken (eenmalig en na nieuwe migraties)

```bash
(
  source .env
  export ConnectionStrings__PortfolioDatabase="Server=localhost,1436;Database=PortfolioDatabase;User Id=sa;Password=${MSSQL_SA_PASSWORD};Encrypt=True;TrustServerCertificate=True"
  dotnet ef database update --project PortfolioApi
)
```

## Backend en frontend starten

```bash
docker compose up -d --build
```

Website: http://localhost:8080

API: http://localhost:8080/api/projects

Stoppen kan met `docker compose down`. De gegevens blijven bewaard in `portfolio-data`. Gebruik geen `docker compose down -v`.

## Database

Lokaal draait SQL Server op `localhost:1436` met database `PortfolioDatabase`, gebruiker `sa` en het wachtwoord uit `.env`.

Azure gebruikt een aparte SQL database. Ik ontwikkel en test lokaal en beheer mijn portfolio inhoud online.

## Rollen

Bezoeker en Gast kunnen alleen lezen. Editor en Admin hebben CRUD rechten.

Nieuwe gebruikers krijgen automatisch de rol Gast. Beheerrollen worden handmatig toegekend via `AspNetUserRoles`. Log daarna opnieuw in.

## Testen

Backend (EF Core InMemory):

```bash
dotnet test PortfolioApi.Tests/PortfolioApi.Tests.csproj -c Release
```

Frontend (vanuit de projectmap):

```bash
cd frontend
npm ci
npm run lint
npm run build
```

## Beveiliging

Authenticatie via Identity cookies, rolgebaseerde autorisatie en CSRF bescherming. Wachtwoorden, secrets en `.env` blijven buiten Git.

Na containervervanging kan opnieuw inloggen nodig zijn.

## CI/CD en Azure

Bij een push naar `main` start `verify`. Na geslaagde controles volgen `publish` en `deploy` als `ENABLE_AZURE_DEPLOYMENT` op `true` staat.

Docker images worden gepubliceerd naar Azure Container Registry en uitgerold naar Azure Container Apps. Nginx stuurt `/api` door naar de interne backend.

Databasegegevens blijven behouden. Migraties en synchronisatie van databasegegevens gebeuren niet automatisch via CI/CD.

## Online portfolio

https://portfolio-web.whitemoss-a9872470.germanywestcentral.azurecontainerapps.io/
