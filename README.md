# Portfolio – WPFW

Persoonlijke portfolio met React, ASP.NET Core, EF Core en SQL Server. Projecten en blogposts bekijken en beheren op basis van gebruikersrollen.

## 1. Lokaal starten

Start Docker Desktop en voer uit vanuit de projecthoofdmap:

```bash
docker compose up -d
```

- Website: http://localhost:8080
- API: http://localhost:8080/api/projects

Stoppen:

```bash
docker compose down
```

Data blijft behouden in het volume `portfolio-data`. Gebruik geen `down -v`.

## 2. Database

Beide verbindingen staan in DBeaver.

| Instelling | Lokaal | Azure |
|---|---|---|
| Verbinding | PortfolioDatabase | PortfolioDatabase-Azure |
| Host | localhost | wpfw-portfolio-sql-sofia.database.windows.net |
| Poort | 1436 | 1433 |
| Database | PortfolioDatabase | PortfolioDatabase |
| User | sa | portfolioadmin |
| Wachtwoord | `.env` | Wachtwoorden-app |

Lokale en online gegevens staan los van elkaar.

## 3. Eerste installatie

Maak een `.env` aan op basis van `.env.example` en stel een wachtwoord in. Behoud een bestaande `.env`.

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

| Resource | Naam |
|---|---|
| Resource Group | rg-wpfw-portfolio |
| Container Registry | wpfwportfoliosofia |
| Environment | portfolio-env-standard |
| Frontend | portfolio-web |
| Backend | portfolio-api |
| SQL Server | wpfw-portfolio-sql-sofia |
| Database | PortfolioDatabase |
| Regio | Germany West Central |

Frontend publiek via HTTPS, backend intern bereikbaar. Nginx stuurt `/api` door naar de backend.

Registrytoegang via Managed Identity en `AcrPull`. De connectionstring staat in Azure Secrets.

HTTPS-herkenning via `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`.

## 5. Rollen

| Rol | Rechten |
|---|---|
| Bezoeker | Lezen |
| Gast | Lezen |
| Editor | CRUD |
| Admin | CRUD |

Nieuwe accounts krijgen automatisch de rol Gast. Beheerrollen worden handmatig toegekend via `AspNetUserRoles`.

Na een rolwijziging opnieuw inloggen.

## 6. Projectstructuur

**Frontend – `frontend/src/`**

- `App.jsx` – routing en navigatie.
- `pages/` – pagina's en CRUD.
- `components/` – kaarten en formulieren.
- `api/` – API-communicatie.
- `auth/` – authenticatie en rollen.

**Backend – `PortfolioApi/`**

- `Controllers/` – endpoints en autorisatie.
- `Services/` – applicatielogica.
- `DTOs/` – API-contracten en validatie.
- `Data/` – DbContext en seeding.
- `Migrations/` – databasestructuur.
- `Program.cs` – configuratie en middleware.

**Infrastructuur**

- `compose.yaml` – lokale containers en volume.
- `PortfolioApi/Dockerfile` – backend-image.
- `frontend/Dockerfile` – frontend-image.
- `frontend/nginx/default.conf.template` – reverse proxy en SPA-fallback.
- `.env.example` – voorbeeldconfiguratie.
- `.github/workflows/ci-cd.yml` – CI/CD.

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
- SecurePolicy: lokaal SameAsRequest, productie Always.
- API-client: `credentials: "include"` en `X-CSRF-TOKEN`.
- Wachtwoorden en secrets blijven buiten Git.
- `.env` wordt niet gecommit.

Data Protection-sleutels zijn niet persistent. Na containervervanging kan opnieuw inloggen nodig zijn.

## 9. CI/CD

GitHub Actions voert automatisch backendtests en de React-build uit.

Automatische imagepublicatie en Azure deployment volgen nog.