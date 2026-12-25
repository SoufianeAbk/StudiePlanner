# StudiePlanner

Webapplicatie waarmee studenten hun vakken, opdrachten en studiesessies beheren en meteen zien welke deadlines dringend of te laat zijn. Een REST API biedt dezelfde functies aan een .NET MAUI-app.

Gemaakt met ASP.NET Core MVC (.NET 11), Razor, Entity Framework Core, Identity Framework en PostgreSQL (Supabase).

## Starten

Nodig: Visual Studio 2026 of de .NET 11 SDK, en een PostgreSQL-databank, bijvoorbeeld een gratis project op [Supabase](https://supabase.com).

Stel eerst de connection string van je databank en een wachtwoord voor de testaccounts in (zie Configuratie). Open daarna `StudiePlanner.slnx` in Visual Studio en druk op F5, of start het project in een terminal:

```
dotnet run --project StudiePlanner
```

De website draait op https://localhost:7215. Bij de eerste start worden de tabellen aangemaakt in het schema `studieplanner` en gevuld met testgegevens.

| Testaccount | Rol |
| --- | --- |
| `admin@studieplanner.test` | Admin |
| `begeleider@studieplanner.test` | Begeleider |
| `lina@studieplanner.test` | Student |
| `noah@studieplanner.test` | Student |
| `yasmine@studieplanner.test` | Student |

Het wachtwoord van de testaccounts kies je zelf, vóór de eerste start. Het heeft minstens 6 tekens, met een hoofdletter, een kleine letter, een cijfer en een leesteken:

```
dotnet user-secrets set "Seed:Wachtwoord" "jouw-wachtwoord" --project StudiePlanner
```

## Configuratie

Geheime gegevens staan nooit in de broncode. Tijdens de ontwikkeling staan ze in User Secrets, in productie in omgevingsvariabelen (met `__` in plaats van `:`, bijvoorbeeld `Email__Wachtwoord`).

| Instelling | Uitleg |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | De PostgreSQL-databank. Voor Supabase: de Session pooler-string, in het formaat van Npgsql |
| `Email:Host` en `Email:Poort` | De SMTP-server, standaard poort 587 |
| `Email:Afzender` | Het adres waarvan de e-mails vertrekken |
| `Email:Gebruikersnaam` en `Email:Wachtwoord` | De login van de SMTP-server |
| `Jwt:Sleutel` | Geheime sleutel voor de API-tokens, minstens 32 tekens. Zonder deze instelling vervallen alle tokens bij een herstart |
| `Seed:Wachtwoord` | Het wachtwoord van de testaccounts. Zonder deze instelling komen er geen testaccounts, en dus ook geen eerste Admin |
| `AllowedHosts` | In productie: de domeinnaam van de website |

Voorbeeld met Gmail, waarvoor je een [app-wachtwoord](https://support.google.com/accounts/answer/185833) nodig hebt:

```
cd StudiePlanner
dotnet user-secrets set "Email:Host" "smtp.gmail.com"
dotnet user-secrets set "Email:Afzender" "naam@gmail.com"
dotnet user-secrets set "Email:Gebruikersnaam" "naam@gmail.com"
dotnet user-secrets set "Email:Wachtwoord" "app-wachtwoord"
```

Zonder `Email:Host` worden e-mails tijdens de ontwikkeling niet verstuurd. De bevestigingslink staat dan in de console en in het logbestand in de map `StudiePlanner/Logs`.

## Rollen

| Rol | Toekenning | Rechten |
| --- | --- | --- |
| Student | Automatisch bij registratie | Eigen vakken, opdrachten, studiesessies, evenementen en dashboard |
| Begeleider | Door een Admin | De planning van alle studenten raadplegen |
| Admin | Door een Admin | Gebruikers beheren en de planning van alle studenten raadplegen |

## Talen

De website is beschikbaar in het Nederlands (standaard), het Engels en het Frans. Kies de taal rechts in het menu (NL, EN of FR). De keuze wordt in een cookie bewaard en geldt voor alle pagina's.

- De vertalingen staan in `Resources/SharedResource.en.resx` en `Resources/SharedResource.fr.resx`. Nederlands is de standaardtaal: de Nederlandse tekst in de code is zelf de sleutel, dus er is geen Nederlands bestand.
- Pagina's, labels, meldingen, validatiefouten, de foutmeldingen van Identity en de e-mails volgen de gekozen taal. Namen van vakken, opdrachten en studenten blijven zoals ze ingevoerd zijn.
- Een taal toevoegen kan met een nieuw `SharedResource.xx.resx` en één regel in `Resources/Talen.cs`.
- De API antwoordt standaard in het Nederlands. Voeg `?culture=en-GB` of `?culture=fr-BE` toe aan de URL om de meldingen in een andere taal te krijgen.

## REST API

Vraag met `POST /api/auth/login` een token op en stuur het mee in de header `Authorization: Bearer <token>`. Fouten komen terug als ProblemDetails.

| Route | Methoden | Toegang |
| --- | --- | --- |
| `/api/auth/register` | POST | Iedereen |
| `/api/auth/login` | POST | Iedereen |
| `/api/auth/me` | GET, PUT | Ingelogd |
| `/api/vakken` en `/api/vakken/{id}` | GET, POST, PUT, DELETE | Student |
| `/api/opdrachten` en `/api/opdrachten/{id}` | GET, POST, PUT, DELETE | Student |
| `/api/opdrachten/{id}/status` | PATCH | Student |
| `/api/studiesessies` en `/api/studiesessies/{id}` | GET, POST, PUT, DELETE | Student |
| `/api/dashboard` | GET | Student |
| `/api/evenementen` en `/api/evenementen/{id}` | GET, DELETE | Student |
| `/api/studenten` en `/api/studenten/{id}` | GET | Begeleider, Admin |

Tijdens de ontwikkeling staat de volledige OpenAPI-documentatie op https://localhost:7215/openapi/v1.json.

## Waar staat wat?

| Onderdeel | Map of bestand |
| --- | --- |
| Opstart, Dependency Injection en logging | `Program.cs` |
| Modellen met data-annotaties | `Models`, `ViewModels` |
| Eigen gebruikersklasse | `Models/ApplicationUser.cs` |
| DbContext, migraties en seeding | `Data` |
| Eigen middleware (cookies en foutafhandeling) | `Middleware` |
| Autorisatie per rol | `[Authorize]` in `Controllers`, menu in `Views/Shared/_Layout.cshtml` |
| Meertaligheid (nl, en, fr) | `Resources`, `Program.cs`, taalkeuze in `Views/Shared/_Layout.cshtml` en `Controllers/HomeController.cs` |
| Registratie, login, profiel en e-mailverificatie | `Services/AccountService.cs` |
| E-mailservice | `Services/EmailSender.cs` |
| Rollen toekennen en gebruikers blokkeren | `Services/GebruikerService.cs` |
| Soft delete (verwijderde rijen blijven bewaard) | `Models/ZachtVerwijderbaar.cs`, `Data/ApplicationDbContext.cs` |
| LINQ in methodesyntax | `Services/OpdrachtService.cs` |
| LINQ in querysyntax | `Services/DashboardService.cs`, `Services/StudentService.cs` |
| REST API | `Controllers/Api` |
