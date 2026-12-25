using System.ComponentModel.DataAnnotations;
using GestionStageEtudiant.API.Middleware;

namespace GestionStageEtudiant.API.DTOs;

public class OffreCreateDto
{
    [Required]
    [MaxLength(150)]
    public string Titre { get; set; } = string.Empty;
    [Required]
    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;
    [DateOnlyNotDefault(ErrorMessage = "DateDebut est obligatoire.")]
    public DateOnly DateDebut { get; set; }
    [Range(1, 3650, ErrorMessage = "La durée doit être comprise entre 1 et 3650 jours.")]
    public int Duree { get; set; }
    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEntreprise doit être supérieur à 0.")]
    public int IdEntreprise { get; set; }
}

public class OffreUpdateDto
{
    [Required]
    public string Titre { get; set; } = string.Empty;
    [Required]
    public string Description { get; set; } = string.Empty;
    [DateOnlyNotDefault(ErrorMessage = "DateDebut est obligatoire.")]
    public DateOnly DateDebut { get; set; }
    [Range(1, 3650, ErrorMessage = "La durée doit être comprise entre 1 et 3650 jours.")]
    public int Duree { get; set; }
    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEntreprise doit être supérieur à 0.")]
    public int IdEntreprise { get; set; }
}

public class OffreResponseDto
{
    [Range(1, int.MaxValue, ErrorMessage = "IdOffre doit être supérieur à 0.")]
    public int IdOffre { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    [DateOnlyNotDefault(ErrorMessage = "DateDebut est obligatoire.")]
    public DateOnly DateDebut { get; set; }
    [Range(1, 3650, ErrorMessage = "La durée doit être comprise entre 1 et 3650 jours.")]
    public int Duree { get; set; }
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEntreprise doit être supérieur à 0.")]
    public int IdEntreprise { get; set; }
}
