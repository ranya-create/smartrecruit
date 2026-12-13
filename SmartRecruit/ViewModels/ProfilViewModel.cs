using System.ComponentModel.DataAnnotations;
namespace SmartRecruit.ViewModels;

public class ProfilViewModel
{
    [Required(ErrorMessage = "Le nom est obligatoire")]
    [Display(Name = "Nom complet")]
    public string NomComplet { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Numéro invalide")]
    [Display(Name = "Téléphone")]
    public string? Telephone { get; set; }

    public List<int> CompetenceIds { get; set; } = new();
}