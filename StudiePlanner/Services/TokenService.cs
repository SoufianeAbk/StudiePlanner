using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using StudiePlanner.Models;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

public class TokenService(SignInManager<ApplicationUser> signInManager, IConfiguration configuration) : ITokenService
{
    private const int GeldigheidInUren = 8;

    public async Task<TokenViewModel> CreateTokenAsync(ApplicationUser gebruiker)
    {
        // Het token krijgt dezelfde claims als de cookie van de website: id, naam, rollen en beveiligingsstempel
        var principal = await signInManager.CreateUserPrincipalAsync(gebruiker);
        var sleutel = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Sleutel"]!));
        var vervaltOp = DateTime.UtcNow.AddHours(GeldigheidInUren);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"],
            Subject = (ClaimsIdentity)principal.Identity!,
            Expires = vervaltOp,
            SigningCredentials = new SigningCredentials(sleutel, SecurityAlgorithms.HmacSha256)
        });

        return new TokenViewModel
        {
            Token = token,
            VervaltOp = vervaltOp,
            Rollen = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
        };
    }
}
