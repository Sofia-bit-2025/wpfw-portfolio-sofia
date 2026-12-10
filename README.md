# Portfolio – WPFW

Een persoonlijke portfolioapplicatie met React, ASP.NET Core en SQL Server.
Bezoekers kunnen projecten en blogposts bekijken; Editor en Admin kunnen deze beheren.

## 1. Database starten

Start Docker Desktop en de bestaande SQL Server-container:

```bash
docker start wpfw-portfolio-sql
```

- Server: localhost,1434
- Database: PortfolioDatabase
- Connection string: `ConnectionStrings:PortfolioDatabase` via .NET User Secrets.

Bij de eerste installatie, na het configureren van de connection string:

```bash
dotnet ef database update --project PortfolioApi
```

Gebruik de bestaande migraties.

## 2. Backend starten

Open een terminal in de solutionmap:

```bash
dotnet restore
dotnet run --project PortfolioApi --launch-profile http
```

API: http://localhost:5180/api/projects

Swagger: http://localhost:5180/swagger

## 3. Frontend starten

Open een tweede terminal in de solutionmap:

```bash
cd frontend
npm ci
npm run dev
```

Open http://localhost:5173.

Laat beide terminals open. Bij volgende starts is `npm run dev` voldoende als de dependencies niet zijn gewijzigd.

## 4. Applicatie verkennen

Bestaande lokale testaccounts:

- `admin@example.com` – Admin
- `editor@example.com` – Editor
- `gast@test.com` – Gast

Gebruik de lokaal ingestelde testwachtwoorden.

Bezoeker en Gast kunnen alleen lezen.
Editor en Admin kunnen ook toevoegen, wijzigen en verwijderen.
Nieuwe accounts krijgen automatisch de rol Gast.

### Lokale roltoekenning

Registreer eerst een gebruiker via de applicatie.

Open lokaal SQL Server:

```bash
docker exec -it wpfw-portfolio-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -d PortfolioDatabase
```

Vervang het voorbeeldadres door de gebruikersnaam van het
geregistreerde account. Kies Editor of Admin.

```sql
INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id
FROM AspNetUsers u
CROSS JOIN AspNetRoles r
WHERE u.NormalizedUserName = N'NIEUW@EXAMPLE.COM'
  AND r.Name = N'Editor'
  AND NOT EXISTS (
      SELECT 1
      FROM AspNetUserRoles ur
      WHERE ur.UserId = u.Id
        AND ur.RoleId = r.Id
  );
GO
```

Log daarna uit en opnieuw in om de actuele rol te gebruiken.
Publieke registratie geeft nooit Editor of Admin.


## 5. Waar vind je de code?

**Frontend**

- `frontend/src/App.jsx` – routing en navigatie.
- `frontend/src/pages/` – pagina's en CRUD acties.
- `frontend/src/components/` – kaarten en formulieren.
- `frontend/src/api/` – API-functies en gedeelde HTTP-client.
- `frontend/src/auth/AuthContext.jsx` – gebruiker en rollen.

**Backend**

- `PortfolioApi/Controllers/` – endpoints en autorisatie.
- `PortfolioApi/Services/` – applicatielogica.
- `PortfolioApi/DTOs/` – API-contracten en validatie.
- `PortfolioApi/Data/` – databasecontext en seeding.
- `PortfolioApi/Program.cs` – configuratie en middleware.

## 6. Testen

Vanuit de solutionmap:

```bash
dotnet test wpfw-portfolio-sofia.slnx
```

Frontend:

```bash
cd frontend
npm run lint
npm run build
```

De backendtests gebruiken EF Core InMemory.

## 7. Lokaal versus productie

De Vite-proxy stuurt lokaal `/api` door naar ASP.NET Core.

Identity gebruikt HttpOnly-cookies met SameSite Lax.
De antiforgery-cookie gebruikt SameSite Strict.
SecurePolicy is lokaal SameAsRequest en in productie Always.

De API-client stuurt cookies mee via `credentials: "include"`
en gebruikt `X-CSRF-TOKEN` bij schrijfverzoeken.

Bij deployment moeten HTTPS, cookies, CSRF en de reverse proxy
worden gecontroleerd. Wachtwoorden blijven buiten Git.
