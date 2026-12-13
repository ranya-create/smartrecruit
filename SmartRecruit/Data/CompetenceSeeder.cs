using Microsoft.EntityFrameworkCore;
using SmartRecruit.Models;
namespace SmartRecruit.Data;

public static class CompetenceSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.Competences.AnyAsync()) return;

        var noms = new[] { "C#", "ASP.NET Core", "SQL Server", "Entity Framework Core",
            "Java", "Python", "JavaScript", "React", "Angular", "Docker", "Git",
            "Linux", "UML", "Réseaux" };

        db.Competences.AddRange(noms.Select(n => new Competence { Nom = n }));
        await db.SaveChangesAsync();
    }
}