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

Na het inloggen komt een student meteen op het dashboard en een begeleider of admin op het studentenoverzicht (`HomeController.Index`).

## Databank

De databank is PostgreSQL op Supabase. Entity Framework Core maakt de tabellen aan met de migraties in `Data/Migrations`, allemaal in het schema `studieplanner`. Dat eigen schema is bewust: tabellen in het schema `public` van Supabase zijn ook via de publieke Data API bereikbaar. De migratiegeschiedenis van EF staat in de tabel `__EFMigrationsHistory`, ook in dat schema. Het tabblad Migrations van Supabase blijft leeg, want dat toont enkel migraties die via Supabase zelf zijn uitgevoerd.

```mermaid
erDiagram
    AspNetUsers ||--o{ Vakken : "GebruikerId"
    AspNetUsers ||--o{ Evenementen : "GebruikerId"
    Vakken ||--o{ Opdrachten : "VakId"
    Opdrachten ||--o{ Studiesessies : "OpdrachtId"
    AspNetUsers ||--o{ AspNetUserRoles : "UserId"
    AspNetRoles ||--o{ AspNetUserRoles : "RoleId"
```

| Tabel | Model | Kolommen |
| --- | --- | --- |
| `AspNetUsers` | `ApplicationUser` | De standaardkolommen van Identity, plus `Voornaam`, `Achternaam`, `Opleiding`, `Studiejaar`, `RegistratieDatum` en `LaatsteLogin` |
| `AspNetRoles` en `AspNetUserRoles` | Identity | De drie rollen, en welke gebruiker welke rol heeft |
| `Vakken` | `Vak` | `Naam`, `Code`, `Studiepunten`, `Semester`, `GebruikerId` |
| `Opdrachten` | `Opdracht` | `VakId`, `Titel`, `Beschrijving`, `Deadline`, `Status`, `Prioriteit`, `GeschatteUren` |
| `Studiesessies` | `Studiesessie` | `OpdrachtId`, `Datum`, `DuurInMinuten`, `Notitie` |
| `Evenementen` | `Evenement` | `Titel`, `Datum`, `GebruikerId` |

- **Relaties:** een gebruiker heeft veel vakken en evenementen, een vak veel opdrachten en een opdracht veel studiesessies. Elke relatie is een foreign key met `ON DELETE CASCADE`.
- **Gebruikers in de eigen tabellen:** `ApplicationUser` erft van `IdentityUser`, dus een student is een rij in `AspNetUsers`, en `Vakken` en `Evenementen` verwijzen er met `GebruikerId` naar. Elke service filtert op die id (een opdracht via het vak), zodat een student enkel zijn eigen gegevens ziet.
- **Kolomtypes:** de maximale lengtes komen uit de data-annotaties van de modellen, bijvoorbeeld 100 tekens voor `Opdrachten.Titel`. `Status` en `Prioriteit` zijn enums die als geheel getal worden bewaard. Een `DateTime` staat als `timestamp without time zone` en een `DateOnly` als `date`.
- **Berekend, niet bewaard:** `Urgentie`, `VakNaam`, `OpdrachtTitel`, `DagenResterend` en `Verlopen`.
- **Soft delete:** vakken, opdrachten, studiesessies en evenementen worden niet echt gewist. Verwijderen vult `VerwijderdOp`, en een filter op de `DbContext` laat zulke rijen in elke query weg. Een vak verwijderen markeert ook zijn opdrachten en studiesessies, een opdracht ook zijn studiesessies.
- **Seeding:** `Data/DbSeeder.cs` migreert de databank bij elke start en vult elke lege tabel: de drie rollen, vijf testaccounts, vijf vakken per teststudent, vier opdrachten per vak, studiesessies voor de opdrachten die bezig of afgerond zijn en drie evenementen per student. De vakken, opdrachten en studiesessies krijgen enkel de teststudenten. De evenementen krijgt elke student, ook een nieuwe gebruiker bij de registratie. Een zacht verwijderde rij telt mee als niet leeg, dus verwijderde testgegevens komen niet terug.

## Talen

De website is beschikbaar in het Nederlands (standaard), het Engels en het Frans. Kies de taal rechts in het menu (NL, EN of FR). De keuze wordt in een cookie bewaard en geldt voor alle pagina's.

- De vertalingen staan in `Resources/SharedResource.en.resx` en `Resources/SharedResource.fr.resx`. Nederlands is de standaardtaal: de Nederlandse tekst in de code is zelf de sleutel, dus er is geen Nederlands bestand.
- Pagina's, labels, meldingen, validatiefouten, de foutmeldingen van Identity en de e-mails volgen de gekozen taal. Namen van vakken, opdrachten en studenten blijven zoals ze ingevoerd zijn.
- Een taal toevoegen kan met een nieuw `SharedResource.xx.resx` en één regel in `Resources/Talen.cs`.
- De API antwoordt standaard in het Nederlands. Voeg `?culture=en-GB` of `?culture=fr-BE` toe aan de URL om de meldingen in een andere taal te krijgen.

## AJAX

Op drie pagina's wordt een deel van de pagina vernieuwd zonder de hele pagina te herladen:

| Pagina | Wat gebeurt er |
| --- | --- |
| Opdrachten (student) | De lijst verandert zodra je het vak, de status of de sortering wijzigt. |
| Studenten (begeleider en admin) | De lijst filtert terwijl je een naam typt. |
| Dashboard (student) | Een verlopen evenement verwijderen, met een melding boven de lijst. |

- Het script staat in `wwwroot/js/ajax.js` en gebruikt `fetch`. Een formulier met `data-ajax-filter` (GET) of `data-ajax-actie` (POST) wordt automatisch vernieuwd. `data-melding` bevat de melding bij een geslaagde actie.
- Zo'n aanvraag stuurt de header `X-Requested-With: XMLHttpRequest` mee. De controller herkent dat met `Request.IsAjax()` en geeft dan enkel een partial view terug (`_OpdrachtenLijst`, `_StudentenTabel` of `_Evenementen`), anders de hele pagina.
- Zonder JavaScript blijven de formulieren werken: de knop Filteren of Zoeken laadt dan de hele pagina en verwijderen volgt de redirect met een melding.
- De autorisatie is ongewijzigd, want elke aanvraag loopt door dezelfde controller met `[Authorize]`. Is de sessie verlopen, dan laadt de pagina opnieuw en volgt de loginpagina.
- De foutmelding en de andere teksten komen uit dezelfde vertaalbestanden als de rest van de website.

## REST API

De API zit in dezelfde applicatie als de website (`Controllers/Api`) en gebruikt dezelfde services, modellen en databank. Daardoor gelden dezelfde regels: een student ziet enkel zijn eigen gegevens en een begeleider of admin kan enkel raadplegen.

- Alle API-controllers erven van `ApiControllerBase`: JSON, een verplicht JWT-token (de website gebruikt een cookie) en ProblemDetails bij fouten.
- Vraag met `POST /api/auth/login` een token op en stuur het mee in de header `Authorization: Bearer <token>`.
- De modellen gaan rechtstreeks over de lijn. Relaties staan niet in de JSON (`[JsonIgnore]`), berekende velden wel (`urgentie`, `vakNaam`, `opdrachtTitel`, `dagenResterend` en `verlopen`), zodat de app minder aanvragen nodig heeft.
- Enums staan als tekst in de JSON, bijvoorbeeld `"status": "Bezig"`. Een getal wordt geweigerd met een 400.
- Ongeldige invoer geeft een 400 met de fout per veld, op basis van dezelfde data-annotaties als de website.
- Statuscodes: 200 en 201 bij succes, 204 na een wijziging of verwijdering, 400 bij ongeldige invoer, 401 zonder geldig token, 403 met de verkeerde rol en 404 als iets niet bestaat of van iemand anders is.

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
| `/api/evenementen` en `/api/evenementen/{id}` | GET, POST, PUT, DELETE | Student |
| `/api/studenten` en `/api/studenten/{id}` | GET | Begeleider, Admin |

Filteren kan met queryparameters: `GET /api/opdrachten?vakId=3&status=Bezig&aflopend=true`, `GET /api/studiesessies?opdrachtId=12` en `GET /api/studenten?zoekterm=lina`. De status is `NogTeStarten`, `Bezig` of `Afgerond`.

Een opdracht ziet er zo uit in JSON:

```json
{
  "id": 49,
  "vakId": 13,
  "titel": "Inleidende oefeningen",
  "beschrijving": "Oefeningen van de eerste drie lessen.",
  "deadline": "2026-12-02T23:59:00",
  "status": "Afgerond",
  "prioriteit": "Laag",
  "geschatteUren": 4,
  "urgentie": "Afgerond",
  "vakNaam": "Application Architecture"
}
```

### Swagger UI

Tijdens de ontwikkeling kun je de API uitproberen in Swagger UI op https://localhost:7215/swagger. De pagina toont alle routes, de modellen en de mogelijke antwoorden.

1. Open `POST /api/auth/login`, klik op **Try it out**, vul je e-mailadres en wachtwoord in en klik op **Execute**.
2. Kopieer het `token` uit het antwoord, klik rechtsboven op **Authorize** en plak het token, zonder `Bearer`.
3. Alle acties met een slotje sturen het token nu mee. Het token blijft bewaard als je de pagina vernieuwt en vervalt na 8 uur.

De volledige OpenAPI-documentatie waar Swagger UI op steunt, staat op https://localhost:7215/openapi/v1.json. Beide zijn enkel beschikbaar in de ontwikkelomgeving.

### Een app koppelen (.NET MAUI)

Zo gebruikt een app, zoals de .NET MAUI-app, de API:

1. **Basisadres:** `https://localhost:7215` tijdens de ontwikkeling. In een Android-emulator is `localhost` de emulator zelf, gebruik daar `https://10.0.2.2:7215`. Het ontwikkelcertificaat is voor dat adres niet geldig, dus laat de app het in een debug-build toch aanvaarden.
2. **Inloggen:** `POST /api/auth/login` met `email` en `wachtwoord`. Het antwoord bevat het token, het tijdstip waarop het vervalt (UTC) en de rollen: `{ "token": "eyJ...", "vervaltOp": "2026-12-27T01:42:11Z", "rollen": ["Student"] }`. Een fout wachtwoord, een niet-bevestigd e-mailadres en een geblokkeerd account geven een 401 met de reden in `detail`.
3. **Token bewaren:** in `SecureStorage`. `Preferences` is niet versleuteld.
4. **Token meesturen:** in de header `Authorization: Bearer <token>` bij elke aanvraag. Het token is 8 uur geldig.
5. **Token vervalt:** na 8 uur geeft de API een 401. Dat gebeurt ook meteen als een admin het account blokkeert of de rol wijzigt, want de API controleert bij elke aanvraag de beveiligingsstempel van de gebruiker. De app toont dan opnieuw het inlogscherm.
6. **Startscherm:** `GET /api/dashboard` geeft in één antwoord de te late opdrachten, de komende deadlines, de evenementen, de voortgang per vak en de studietijd van de voorbije week.

Voorbeeld in C# voor stap 2 tot en met 4:

```csharp
using System.Net.Http.Headers;
using System.Net.Http.Json;

var client = new HttpClient { BaseAddress = new Uri("https://localhost:7215") };

// Inloggen (email en wachtwoord komen uit het inlogscherm) en het token veilig bewaren
var antwoord = await client.PostAsJsonAsync("api/auth/login", new { email, wachtwoord });
antwoord.EnsureSuccessStatusCode();
var token = (await antwoord.Content.ReadFromJsonAsync<TokenAntwoord>())!;
await SecureStorage.Default.SetAsync("token", token.Token);

// Het token meesturen bij elke aanvraag
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
var opdrachten = await client.GetFromJsonAsync<List<Opdracht>>("api/opdrachten?status=Bezig");

// De antwoorden bewaart de app in klassen met dezelfde velden als de JSON
public record TokenAntwoord(string Token, DateTime VervaltOp, List<string> Rollen);
public record Opdracht(int Id, string Titel, DateTime Deadline, string Status, string Urgentie, string? VakNaam);
```

## Waar staat wat?

| Onderdeel | Map of bestand |
| --- | --- |
| Opstart, Dependency Injection en logging | `Program.cs` |
| Modellen met data-annotaties | `Models`, `ViewModels` |
| Eigen gebruikersklasse | `Models/ApplicationUser.cs` |
| DbContext, migraties en seeding | `Data` |
| Eigen middleware (cookies en foutafhandeling) | `Middleware` |
| Autorisatie per rol | `[Authorize]` in `Controllers`, menu in `Views/Shared/_Layout.cshtml` |
| Gebruiksvriendelijkheid (scrollbare tabellen, meldingen bij lege lijsten, actief menu-item, menu dat op smalle schermen inklapt) | `table-responsive` en de lege-lijstmeldingen in `Views`, het actieve menu-item en het inklappende menu in `Views/Shared/_Layout.cshtml` |
| Evenementen toevoegen, wijzigen en verwijderen (de lijst staat op het dashboard) | `Controllers/EvenementenController.cs`, `Services/EvenementService.cs`, `Views/Evenementen` en `Views/Shared/_Evenementen.cshtml` |
| Meertaligheid (nl, en, fr) | `Resources`, `Program.cs`, taalkeuze in `Views/Shared/_Layout.cshtml` en `Controllers/HomeController.cs` |
| AJAX (opdrachten, studenten, evenementen) | `wwwroot/js/ajax.js`, de partials `_OpdrachtenLijst`, `_StudentenTabel` en `_Evenementen`, `Controllers/HttpRequestExtensions.cs` |
| Registratie, login, profiel en e-mailverificatie | `Services/AccountService.cs` |
| E-mailservice | `Services/EmailSender.cs` |
| Rollen toekennen en gebruikers blokkeren | `Services/GebruikerService.cs` |
| Soft delete (verwijderde rijen blijven bewaard) | `Models/ZachtVerwijderbaar.cs`, `Data/ApplicationDbContext.cs` |
| LINQ in methodesyntax | `Services/OpdrachtService.cs` |
| LINQ in querysyntax | `Services/DashboardService.cs`, `Services/StudentService.cs` |
| REST API | `Controllers/Api` |
| Swagger UI en OpenAPI-documentatie | `Program.cs` (`AddOpenApi` en `UseSwaggerUI`) |
| JWT (token aanmaken en controleren) | `Services/TokenService.cs`, `Program.cs` |
