using System.ComponentModel.DataAnnotations;

namespace GestionStageEtudiant.API.DTOs;

public class CandidatureCreateDto
{
    public DateOnly DateCandidature { get; set; }
    [Required]
    public string Statut { get; set; } = string.Empty;
    public int IdEtudiant { get; set; }
    public int IdOffre { get; set; }
}

public class CandidatureUpdateDto
{
    public DateOnly DateCandidature { get; set; }
    [Required]
    public string Statut { get; set; } = string.Empty;
    public int IdEtudiant { get; set; }
    public int IdOffre { get; set; }
}

public class CandidatureResponseDto
{
    public int IdCandidature { get; set; }
    public DateOnly DateCandidature { get; set; }
    public string Statut { get; set; } = string.Empty;
    public int IdEtudiant { get; set; }
    public int IdOffre { get; set; }
}
