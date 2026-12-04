# Portfolio API – WPFW

## 1. Beschrijving

ASP.NET Core Web API voor het beheren van projecten en
blogposts binnen een persoonlijke portfolioapplicatie.

De API ondersteunt CRUD, authenticatie, rolgebaseerde
autorisatie en permanente opslag in SQL Server.

## 2. Technologieën

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10.0.12
- ASP.NET Core Identity 10.0.12
- SQL Server
- Docker Desktop
- Swashbuckle.AspNetCore 10.3.1 (Swagger UI)
- xUnit 2.9.3
- EF Core InMemory 10.0.12
- ASP.NET Core MVC Testing 10.0.12

## 3. Architectuur

| Onderdeel          | Verantwoordelijkheid                         |
| ------------------ | -------------------------------------------- |
| Controllers        | HTTP-verzoeken en responses verwerken        |
| Services           | Applicatielogica en databasebewerkingen      |
| Models             | Database-entiteiten definiëren               |
| DTOs               | API-contracten en invoervalidatie            |
| Data               | DbContext, modelconfiguratie en role seeding |
| Migrations         | Databaseschema beheren                       |
| Program.cs         | Dependency injection en middleware           |
| PortfolioApi.Tests | Geautomatiseerde integratietests             |

## 4. API-endpoints

### Projecten

| Methode | Endpoint           | Toegang       |
| ------- | ------------------ | ------------- |
| GET     | /api/projects      | Iedereen      |
| GET     | /api/projects/{id} | Iedereen      |
| POST    | /api/projects      | Editor, Admin |
| PUT     | /api/projects/{id} | Editor, Admin |
| DELETE  | /api/projects/{id} | Editor, Admin |

### Blogposts

| Methode | Endpoint            | Toegang       |
| ------- | ------------------- | ------------- |
| GET     | /api/blogposts      | Iedereen      |
| GET     | /api/blogposts/{id} | Iedereen      |
| POST    | /api/blogposts      | Editor, Admin |
| PUT     | /api/blogposts/{id} | Editor, Admin |
| DELETE  | /api/blogposts/{id} | Editor, Admin |

### Authenticatie en beveiliging

| Methode | Endpoint           | Functie                             |
| ------- | ------------------ | ----------------------------------- |
| POST    | /api/auth/register | Account registreren                 |
| POST    | /api/auth/login    | Aanmelden                           |
| POST    | /api/auth/logout   | Afmelden                            |
| GET     | /api/auth/me       | Huidige gebruiker en rollen ophalen |
| GET     | /api/security/csrf | CSRF-token ophalen                  |

## 5. Authenticatie en autorisatie

ASP.NET Core Identity beheert accounts, wachtwoorden,
rollen en authenticatiecookies.

| Rol    | Rechten                                   |
| ------ | ----------------------------------------- |
| Gast   | Projecten en blogposts lezen              |
| Editor | Lezen, toevoegen, wijzigen en verwijderen |
| Admin  | Lezen, toevoegen, wijzigen en verwijderen |

Nieuwe gebruikers krijgen automatisch de rol Gast.

Schrijfacties voor projecten en blogposts zijn beveiligd
met rolgebaseerde autorisatie.

### HTTP-statuscodes

- 200: verzoek geslaagd.
- 201: resource aangemaakt.
- 204: verzoek geslaagd zonder responsebody.
- 400: ongeldige invoer of CSRF-validatie mislukt.
- 401: niet aangemeld of ongeldige inloggegevens.
- 403: onvoldoende rechten.
- 404: resource niet gevonden.
- 500: interne serverfout.

## 6. Beveiliging

### Cookies

- HttpOnly ingeschakeld.
- SameSite ingesteld op Lax voor authenticatiecookies.
- Secure cookies verplicht in Production.

### CSRF

Schrijfverzoeken worden centraal gecontroleerd met
AutoValidateAntiforgeryTokenAttribute.

Haal vóór een POST-, PUT- of DELETE-verzoek een
requesttoken op via:

    GET /api/security/csrf

Stuur het token mee in de header:

    X-CSRF-TOKEN

De bijbehorende antiforgery-cookie moet eveneens worden
meegestuurd.

Haal na een wijziging van de authenticatiestatus
een nieuw token op.

### Configuratie

Wachtwoorden en connection strings worden niet
opgeslagen in de Git-repository.

## 7. Database

De reguliere applicatie gebruikt SQL Server via Docker.

- Container: wpfw-portfolio-sql
- Host: 127.0.0.1
- Hostpoort: 1434
- Database: PortfolioDatabase

De connection string wordt lokaal ingesteld via
.NET User Secrets:

    ConnectionStrings:PortfolioDatabase

### Migraties

- InitialCreate
- AddIdentity

EF Core beheert de tabellen voor projecten, blogposts
en ASP.NET Core Identity.

## 8. Lokaal starten

Voer de commando's uit vanuit de hoofdmap van
de repository.

Benodigdheden:

- .NET 10 SDK
- Docker Desktop
- Geconfigureerde SQL Server-container
- EF Core CLI versie 10
- Geldige lokale connection string

### Database starten

    docker start wpfw-portfolio-sql

### Packages herstellen

    dotnet restore PortfolioApi/PortfolioApi.csproj

### Migraties toepassen

    dotnet ef database update --project PortfolioApi --startup-project PortfolioApi

### Backend starten

    dotnet run --project PortfolioApi

Lokaal API-adres:

    http://localhost:5180

Swagger UI in Development:

    http://localhost:5180/swagger

## 9. Testen

Het afzonderlijke testproject gebruikt xUnit,
WebApplicationFactory en EF Core InMemory.

Iedere testfactory gebruikt een unieke tijdelijke
InMemory-database.

Er is geen afzonderlijke permanente SQL Server-testdatabase.

### Alle tests uitvoeren

    dotnet test PortfolioApi.Tests/PortfolioApi.Tests.csproj --verbosity minimal

### Geteste onderdelen

- Publieke GET-endpoints.
- Registratie en login.
- Logout en gebruikerssessie.
- Rolgebaseerde autorisatie.
- CRUD voor projecten en blogposts.
- CSRF-tokenvalidatie.
- Cookieconfiguratie.
- Registratiefoutafhandeling.
- InMemory-databaseprovider.

Laatst gecontroleerd resultaat: 43 geslaagde tests,
0 mislukte tests en 0 overgeslagen tests.

## 10. Technische aandachtspunten

- InMemory test geen volledige SQL Server-specifieke
  databasefunctionaliteit.
- Lijstqueries bevatten nog geen pagination.
- Gelijktijdige wijzigingen hebben geen expliciete
  concurrencybeveiliging.
- Mislukte accountverwijderingen worden gelogd,
  maar niet automatisch hersteld.
- Gedeeltelijke foutafhandeling van GitHub-verzoeken
  wordt meegenomen bij de React-uitwerking.
- Productie-HTTPS en deployment moeten nog worden
  gevalideerd.

## 11. Verdere ontwikkeling

Opdracht 5:
React-frontend, componenten, routing, API-integratie,
CRUD-formulieren en authenticatie.

Opdracht 6:
Containerisatie, CI/CD en deployment.

Deze onderdelen zijn nog niet gerealiseerd.

## 12. GitHub

https://github.com/Sofia-bit-2025/wpfw-portfolio-sofia.git
