using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartRecruit.Models;
namespace SmartRecruit.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Competence> Competences => Set<Competence>();
    public DbSet<ProfilCandidat> ProfilsCandidat => Set<ProfilCandidat>();
    public DbSet<CandidatCompetence> CandidatCompetences => Set<CandidatCompetence>();
    public DbSet<Offre> Offres => Set<Offre>();
    public DbSet<OffreCompetence> OffreCompetences => Set<OffreCompetence>();
    public DbSet<Candidature> Candidatures => Set<Candidature>();
    public DbSet<Entretien> Entretiens => Set<Entretien>();
    public DbSet<HistoriqueStatut> HistoriqueStatuts => Set<HistoriqueStatut>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<OffreCompetence>().HasKey(x => new { x.OffreId, x.CompetenceId });
        b.Entity<CandidatCompetence>().HasKey(x => new { x.ProfilCandidatId, x.CompetenceId });

        // Règle : une seule candidature par offre et par candidat
        b.Entity<Candidature>().HasIndex(c => new { c.OffreId, c.CandidatId }).IsUnique();

        // Évite les "multiple cascade paths" de SQL Server
        b.Entity<Offre>().HasOne(o => o.Recruteur).WithMany().HasForeignKey(o => o.RecruteurId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Candidature>().HasOne(c => c.Candidat).WithMany().HasForeignKey(c => c.CandidatId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<HistoriqueStatut>().HasOne(h => h.Auteur).WithMany().HasForeignKey(h => h.AuteurId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Notification>().HasOne(n => n.User).WithMany().HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Competence>().HasIndex(c => c.Nom).IsUnique();
    }
}