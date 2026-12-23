using System.ComponentModel.DataAnnotations;
using GestionStageEtudiant.API.Middleware;

namespace GestionStageEtudiant.API.DTOs;

public class ConventionCreateDto
{
    [DateOnlyNotDefault(ErrorMessage = "DateCreation est obligatoire.")]
    public DateOnly DateCreation { get; set; }
    [DateOnlyNotDefault(ErrorMessage = "DateDebut est obligatoire.")]
    public DateOnly DateDebut { get; set; }
    [DateOnlyNotDefault(ErrorMessage = "DateFin est obligatoire.")]
    public DateOnly DateFin { get; set; }
    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdAdministrateur doit être supérieur à 0.")]
    public int IdAdministrateur { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdEntreprise doit être supérieur à 0.")]
    public int IdEntreprise { get; set; }
}

public class ConventionUpdateDto
{
    [DateOnlyNotDefault(ErrorMessage = "DateCreation est obligatoire.")]
    public DateOnly DateCreation { get; set; }
    [DateOnlyNotDefault(ErrorMessage = "DateDebut est obligatoire.")]
    public DateOnly DateDebut { get; set; }
    [DateOnlyNotDefault(ErrorMessage = "DateFin est obligatoire.")]
    public DateOnly DateFin { get; set; }
    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdAdministrateur doit être supérieur à 0.")]
    public int IdAdministrateur { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdEntreprise doit être supérieur à 0.")]
    public int IdEntreprise { get; set; }
}

public class ConventionResponseDto
{
    public int IdConvention { get; set; }
    [DateOnlyNotDefault(ErrorMessage = "DateCreation est obligatoire.")]
    public DateOnly DateCreation { get; set; }
    [DateOnlyNotDefault(ErrorMessage = "DateDebut est obligatoire.")]
    public DateOnly DateDebut { get; set; }
    [DateOnlyNotDefault(ErrorMessage = "DateFin est obligatoire.")]
    public DateOnly DateFin { get; set; }
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdAdministrateur doit être supérieur à 0.")]
    public int IdAdministrateur { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdEntreprise doit être supérieur à 0.")]
    public int IdEntreprise { get; set; }
}
