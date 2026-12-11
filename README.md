# Portfolio – WPFW

Mijn portfolio met React, ASP.NET Core, EF Core en SQL Server. Projecten en blogposts bekijken en beheren op basis van rollen.

## 1. Lokaal starten

Start Docker Desktop en voer uit:

```bash
docker compose up -d
```

Website: http://localhost:8080

API: http://localhost:8080/api/projects

Stoppen:

```bash
docker compose down
```

Data blijft bewaard in `portfolio-data`. Gebruik geen `docker compose down -v`.

## 2. Database

Beide verbindingen staan in DBeaver.

**Lokaal – PortfolioDatabase**

- Host: `localhost`
- Poort: `1436`
- Database: `PortfolioDatabase`
- User: `sa`
- Wachtwoord: `.env`

**Azure – PortfolioDatabase-Azure**

- Host: `wpfw-portfolio-sql-sofia.database.windows.net`
- Poort: `1433`
- Database: `PortfolioDatabase`
- User: `portfolioadmin`
- Wachtwoord: Wachtwoorden-app

Beide databases staan los van elkaar.

## 3. Eerste installatie

Maak een `.env` aan op basis van `.env.example` en stel een sterk wachtwoord in. Behoud een bestaande `.env`.

Database starten:

```bash
docker compose up -d --wait db
```

Migraties uitvoeren:

```bash
(
  source .env
  export ConnectionStrings__PortfolioDatabase="Server=localhost,1436;Database=PortfolioDatabase;User Id=sa;Password=${MSSQL_SA_PASSWORD};Encrypt=True;TrustServerCertificate=True"
  dotnet ef database update --project PortfolioApi
)
```

Applicatie bouwen en starten:

```bash
docker compose up -d --build
```

## 4. Azure

Website:
https://portfolio-web.whitemoss-a9872470.germanywestcentral.azurecontainerapps.io/

Resources:

- Resource Group: `rg-wpfw-portfolio`
- Registry: `wpfwportfoliosofia`
- Environment: `portfolio-env-standard`
- Frontend: `portfolio-web`
- Backend: `portfolio-api`
- SQL Server: `wpfw-portfolio-sql-sofia`
- Database: `PortfolioDatabase`
- Regio: Germany West Central

Frontend publiek via HTTPS, backend intern bereikbaar. Nginx stuurt `/api` door naar de backend.

Registrytoegang via Managed Identity en `AcrPull`. Connectionstring in Azure Secrets.

HTTPS-herkenning via `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`.

## 5. Rollen

- Bezoeker en Gast: alleen lezen.
- Editor en Admin: volledige CRUD.

Nieuwe gebruikers krijgen automatisch Gast. Beheerrollen worden handmatig toegekend via `AspNetUserRoles`. Daarna opnieuw inloggen.

## 6. Projectstructuur

**Frontend – `frontend/src/`**

- `App.jsx` – routing en navigatie.
- `pages/` – pagina's en CRUD.
- `components/` – kaarten en formulieren.
- `api/` – API-verzoeken.
- `auth/` – authenticatie en rollen.

**Backend – `PortfolioApi/`**

- `Controllers/` – endpoints en autorisatie.
- `Services/` – applicatielogica.
- `DTOs/` – gegevensoverdracht en validatie.
- `Data/` – DbContext en seeding.
- `Migrations/` – databaseschema.
- `Program.cs` – configuratie en middleware.

**Infrastructuur**

- `compose.yaml` – containers en volume.
- `PortfolioApi/Dockerfile` – backend-image.
- `frontend/Dockerfile` – frontend-image.
- `frontend/nginx/default.conf.template` – reverse proxy en SPA-fallback.
- `.env.example` – voorbeeldconfiguratie.
- `.github/workflows/ci-cd.yml` – pipeline.

## 7. Testen

Backend:

```bash
dotnet test PortfolioApi.Tests/PortfolioApi.Tests.csproj -c Release
```

Frontend:

```bash
cd frontend
npm ci
npm run lint
npm run build
```

Backendtests gebruiken EF Core InMemory.

## 8. Beveiliging

- Identity-cookies: HttpOnly en SameSite Lax.
- Antiforgery-cookie: SameSite Strict.
- SecurePolicy: lokaal SameAsRequest, online Always.
- API-client: `credentials: "include"` en `X-CSRF-TOKEN`.
- Wachtwoorden, secrets en `.env` blijven buiten Git.

Na containervervanging kan opnieuw inloggen nodig zijn. Data Protection-sleutels zijn niet persistent.

## 9. CI/CD

Bij een push naar `main` start GitHub Actions automatisch:

- `verify` – testen en React-build.
- `publish` – images bouwen en pushen naar ACR.
- `deploy` – nieuwe versie op Azure zetten.

Azure-login via OIDC. Image-tags op basis van de commit-SHA.

Eerste deployment: `b17a6d3`.

Tweede deployment: `1911478`.

