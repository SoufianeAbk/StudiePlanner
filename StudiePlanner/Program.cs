using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Events;
using StudiePlanner.Data;
using StudiePlanner.Identity;
using StudiePlanner.Middleware;
using StudiePlanner.Models;
using StudiePlanner.Resources;
using StudiePlanner.Services;

var builder = WebApplication.CreateBuilder(args);

// Logging: naast de console ook naar een logbestand per dag, zonder de details van het framework
builder.Logging.AddSerilog(new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .WriteTo.File("Logs/studieplanner-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger(), dispose: true);

// Databank
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "studieplanner")));
builder.Services.AddScoped<DbSeeder>();

// Identity: eigen gebruikersklasse, rollen en een verplicht bevestigd e-mailadres
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn.RequireConfirmedEmail = true)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddErrorDescriber<VertaaldeIdentityErrorDescriber>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options => options.AccessDeniedPath = "/Home/Fout/403");

// Een blokkering of rolwijziging geldt meteen: elke aanvraag controleert de beveiligingsstempel
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);

// JWT voor de API. Zonder ingestelde sleutel krijgt elke start een willekeurige sleutel
builder.Configuration["Jwt:Sleutel"] ??= RandomNumberGenerator.GetHexString(64);
builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Sleutel"]!))
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var signInManager = context.HttpContext.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>();
            if (await signInManager.ValidateSecurityStampAsync(context.Principal) is null)
                context.Fail("Het token is niet langer geldig.");
        }
    };
});

// Meertaligheid: Nederlands is de standaardtaal, de vertalingen staan in Resources/SharedResource.en.resx en .fr.resx
builder.Services.AddLocalization();

// MVC en API. Enums staan als tekst in de JSON en in de OpenAPI-documentatie
var enumAlsTekst = new JsonStringEnumConverter(allowIntegerValues: false);
builder.Services
    .AddControllersWithViews(options => options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()))
    // De meldingen en labels van de data-annotaties komen uit dezelfde vertalingen
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)))
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(enumAlsTekst));
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(enumAlsTekst));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(options =>
{
    // Zo toont Swagger UI een knop "Authorize" waarmee je het JWT-token invult
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            [JwtBearerDefaults.AuthenticationScheme] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Vraag een token op met POST /api/auth/login en vul het hier in, zonder 'Bearer'."
            }
        };
        return Task.CompletedTask;
    });

    // Enkel de acties waarvoor je moet inloggen, krijgen een slotje
    options.AddOperationTransformer((operation, context, _) =>
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        if (metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any())
        {
            operation.Security ??= [];
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, context.Document)] = []
            });
        }
        return Task.CompletedTask;
    });
});

// De standaardmeldingen van het model binden volgen de gekozen taal
builder.Services.AddOptions<MvcOptions>().Configure<IStringLocalizer<SharedResource>>((options, T) =>
{
    var meldingen = options.ModelBindingMessageProvider;
    meldingen.SetValueMustNotBeNullAccessor(_ => T["Dit veld is verplicht."]);
    meldingen.SetValueMustBeANumberAccessor(veld => T["{0} moet een getal zijn.", veld]);
    meldingen.SetAttemptedValueIsInvalidAccessor((waarde, veld) => T["'{0}' is geen geldige waarde voor {1}.", waarde, veld]);
});

// Eigen services
builder.Services.Configure<EmailInstellingen>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IGebruikerService, GebruikerService>();
builder.Services.AddScoped<IVakService, VakService>();
builder.Services.AddScoped<IOpdrachtService, OpdrachtService>();
builder.Services.AddScoped<IStudiesessieService, StudiesessieService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IEvenementService, EvenementService>();
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseHsts();

app.UseHttpsRedirection();

// Nederlands is de standaardtaal. De gekozen taal staat in een cookie (zie HomeController.SetLanguage),
// en voor de API kan ze ook in de URL: ?culture=en-GB&ui-culture=en-GB
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(Talen.Standaard),
    SupportedCultures = Talen.Cultures,
    SupportedUICultures = Talen.Cultures,
    RequestCultureProviders = [new QueryStringRequestCultureProvider(), new CookieRequestCultureProvider()]
});

// Foutcodes zoals 404: ProblemDetails voor de API, een foutpagina voor de website
app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), api => api.UseStatusCodePages());
app.UseWhen(context => !context.Request.Path.StartsWithSegments("/api"), web => web.UseStatusCodePagesWithReExecute("/Home/Fout/{0}"));
app.UseMiddleware<FoutAfhandelingMiddleware>();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<VoorkeurCookieMiddleware>();

// Statische bestanden zijn publiek en slaan de controle van de gebruiker over
app.MapStaticAssets().ShortCircuit();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Swagger UI op /swagger toont het OpenAPI-document en laat de API uitproberen
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "StudiePlanner API";
        options.SwaggerEndpoint("/openapi/v1.json", "StudiePlanner API");
        options.EnablePersistAuthorization(); // het token blijft staan na een vernieuwing van de pagina
    });
}

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<DbSeeder>().SeedAsync();
}

await app.RunAsync();
