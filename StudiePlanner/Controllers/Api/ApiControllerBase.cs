using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StudiePlanner.Controllers.Api;

/// <summary>Basis van alle API-controllers: JSON, een verplichte JWT en ProblemDetails bij fouten.</summary>
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[IgnoreAntiforgeryToken]
public abstract class ApiControllerBase : ControllerBase;
