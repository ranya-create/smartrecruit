using Microsoft.AspNetCore.Identity;
namespace SmartRecruit.Models;

public enum StatutOffre { Brouillon, Publiee, Cloturee }
public enum StatutCandidature { Soumise, Etudiee, Preselectionnee, Entretien, Acceptee, Refusee, Retiree }

public class ApplicationUser : IdentityUser
{
    public string NomComplet { get; set; } = string.Empty;
    public bool EstActif { get; set; } = true;
}

public class Competence
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
}

public class ProfilCandidat
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public string? Telephone { get; set; }
    public string? CvChemin { get; set; }          // stockage privé
    public string? CvNomOriginal { get; set; }
    public List<CandidatCompetence> Competences { get; set; } = new();
}

public class CandidatCompetence
{
    public int ProfilCandidatId { get; set; }
    public ProfilCandidat ProfilCandidat { get; set; } = null!;
    public int CompetenceId { get; set; }
    public Competence Competence { get; set; } = null!;
}

public class Offre
{
    public int Id { get; set; }
    public string Poste { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Lieu { get; set; } = string.Empty;
    public DateTime DateLimite { get; set; }
    public StatutOffre Statut { get; set; } = StatutOffre.Brouillon;
    public string RecruteurId { get; set; } = string.Empty;
    public ApplicationUser Recruteur { get; set; } = null!;
    public List<OffreCompetence> Competences { get; set; } = new();
    public List<Candidature> Candidatures { get; set; } = new();
}

public class OffreCompetence
{
    public int OffreId { get; set; }
    public Offre Offre { get; set; } = null!;
    public int CompetenceId { get; set; }
    public Competence Competence { get; set; } = null!;
    public int Poids { get; set; }                 // 1 à 3
}

public class Candidature
{
    public int Id { get; set; }
    public int OffreId { get; set; }
    public Offre Offre { get; set; } = null!;
    public string CandidatId { get; set; } = string.Empty;
    public ApplicationUser Candidat { get; set; } = null!;
    public string CvChemin { get; set; } = string.Empty;   // version du CV utilisée
    public DateTime DateSoumission { get; set; } = DateTime.UtcNow;
    public StatutCandidature Statut { get; set; } = StatutCandidature.Soumise;
    public List<Entretien> Entretiens { get; set; } = new();
    public List<HistoriqueStatut> Historique { get; set; } = new();
}

public class Entretien
{
    public int Id { get; set; }
    public int CandidatureId { get; set; }
    public Candidature Candidature { get; set; } = null!;
    public DateTime DateHeure { get; set; }
    public int DureeMinutes { get; set; } = 30;
    public string LieuOuLien { get; set; } = string.Empty;
    public bool Annule { get; set; }
}

public class HistoriqueStatut
{
    public int Id { get; set; }
    public int CandidatureId { get; set; }
    public Candidature Candidature { get; set; } = null!;
    public StatutCandidature AncienStatut { get; set; }
    public StatutCandidature NouveauStatut { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string AuteurId { get; set; } = string.Empty;
    public ApplicationUser Auteur { get; set; } = null!;
}

public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public string Message { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public bool Lue { get; set; }
}
