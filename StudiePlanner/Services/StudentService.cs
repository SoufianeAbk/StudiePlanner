using Microsoft.EntityFrameworkCore;
using StudiePlanner.Data;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

public class StudentService(
    ApplicationDbContext context,
    IVakService vakService,
    IOpdrachtService opdrachtService,
    IStudiesessieService studiesessieService) : IStudentService
{
    public async Task<List<StudentViewModel>> GetAllAsync(string? zoekterm)
    {
        var studenten = GetStudenten();

        if (!string.IsNullOrWhiteSpace(zoekterm))
            // PostgreSQL zoekt standaard hoofdlettergevoelig, dus vergelijken we in kleine letters
            studenten = studenten.Where(s => s.Naam.ToLower().Contains(zoekterm.Trim().ToLower()));

        return await studenten.ToListAsync();
    }

    public async Task<StudentDetailViewModel?> GetByIdAsync(string id)
    {
        var student = await GetStudenten().FirstOrDefaultAsync(s => s.Id == id);
        if (student is null) return null;

        return new StudentDetailViewModel
        {
            Student = student,
            Vakken = await vakService.GetAllAsync(id),
            Opdrachten = await opdrachtService.GetAllAsync(id, new OpdrachtFilter()),
            Studiesessies = await studiesessieService.GetAllAsync(id)
        };
    }

    // LINQ in querysyntax: alle gebruikers met de rol Student en hun aantal open en te late opdrachten
    private IQueryable<StudentViewModel> GetStudenten()
    {
        var nu = DateTime.Now;

        return
            from gebruiker in context.Users
            join gebruikerRol in context.UserRoles on gebruiker.Id equals gebruikerRol.UserId
            join rol in context.Roles on gebruikerRol.RoleId equals rol.Id
            where rol.Name == Rollen.Student
            orderby gebruiker.Achternaam, gebruiker.Voornaam
            select new StudentViewModel
            {
                Id = gebruiker.Id,
                Naam = gebruiker.Voornaam + " " + gebruiker.Achternaam,
                Email = gebruiker.Email!,
                Opleiding = gebruiker.Opleiding,
                Studiejaar = gebruiker.Studiejaar,
                AantalOpenstaand = gebruiker.Vakken
                    .SelectMany(v => v.Opdrachten)
                    .Count(o => o.Status != OpdrachtStatus.Afgerond),
                AantalTeLaat = gebruiker.Vakken
                    .SelectMany(v => v.Opdrachten)
                    .Count(o => o.Status != OpdrachtStatus.Afgerond && o.Deadline < nu)
            };
    }
}
