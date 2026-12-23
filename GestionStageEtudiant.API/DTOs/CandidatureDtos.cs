using System.ComponentModel.DataAnnotations;
using GestionStageEtudiant.API.Middleware;

namespace GestionStageEtudiant.API.DTOs;

public class CandidatureCreateDto
{
    [DateOnlyNotDefault(ErrorMessage = "DateCandidature est obligatoire.")]
    public DateOnly DateCandidature { get; set; }
    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdOffre doit être supérieur à 0.")]
    public int IdOffre { get; set; }
}

public class CandidatureUpdateDto
{
    [DateOnlyNotDefault(ErrorMessage = "DateCandidature est obligatoire.")]
    public DateOnly DateCandidature { get; set; }
    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdOffre doit être supérieur à 0.")]
    public int IdOffre { get; set; }
}

public class CandidatureResponseDto
{
    public int IdCandidature { get; set; }
    [DateOnlyNotDefault(ErrorMessage = "DateCandidature est obligatoire.")]
    public DateOnly DateCandidature { get; set; }
    public string Statut { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "IdOffre doit être supérieur à 0.")]
    public int IdOffre { get; set; }
}
