using System.ComponentModel.DataAnnotations;

namespace GestionStageEtudiant.API.DTOs;

public class RapportStageCreateDto
{
    [Required]
    [MaxLength(150)]
    public string Titre { get; set; } = string.Empty;
    [Required]
    [MaxLength(255)]
    public string Contenu { get; set; } = string.Empty;
    public DateOnly DateDepot { get; set; }
    [Required]
    public string Statut { get; set; } = string.Empty;
    public int IdEtudiant { get; set; }
    public int IdAdministrateur { get; set; }
}

public class RapportStageUpdateDto
{
    [Required]
    public string Titre { get; set; } = string.Empty;
    [Required]
    public string Contenu { get; set; } = string.Empty;
    public DateOnly DateDepot { get; set; }
    [Required]
    public string Statut { get; set; } = string.Empty;
    public int IdEtudiant { get; set; }
    public int IdAdministrateur { get; set; }
}

public class RapportStageResponseDto
{
    public int IdRapport { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Contenu { get; set; } = string.Empty;
    public DateOnly DateDepot { get; set; }
    public string Statut { get; set; } = string.Empty;
    public int IdEtudiant { get; set; }
    public int IdAdministrateur { get; set; }
}
