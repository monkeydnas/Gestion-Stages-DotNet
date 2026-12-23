using System.ComponentModel.DataAnnotations;
using GestionStageEtudiant.API.Middleware;

namespace GestionStageEtudiant.API.DTOs;

public class RapportStageCreateDto
{
    [Required]
    [MaxLength(150)]
    public string Titre { get; set; } = string.Empty;
    [Required]
    [MaxLength(10000)]
    public string Contenu { get; set; } = string.Empty;
    [DateOnlyNotDefault(ErrorMessage = "DateDepot est obligatoire.")]
    public DateOnly DateDepot { get; set; }
    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdAdministrateur doit être supérieur à 0.")]
    public int IdAdministrateur { get; set; }
}

public class RapportStageUpdateDto
{
    [Required]
    public string Titre { get; set; } = string.Empty;
    [Required]
    public string Contenu { get; set; } = string.Empty;
    [DateOnlyNotDefault(ErrorMessage = "DateDepot est obligatoire.")]
    public DateOnly DateDepot { get; set; }
    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdAdministrateur doit être supérieur à 0.")]
    public int IdAdministrateur { get; set; }
}

public class RapportStageResponseDto
{
    public int IdRapport { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Contenu { get; set; } = string.Empty;
    [DateOnlyNotDefault(ErrorMessage = "DateDepot est obligatoire.")]
    public DateOnly DateDepot { get; set; }
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdAdministrateur doit être supérieur à 0.")]
    public int IdAdministrateur { get; set; }
}
