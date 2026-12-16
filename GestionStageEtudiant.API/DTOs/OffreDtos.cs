using System.ComponentModel.DataAnnotations;

namespace GestionStageEtudiant.API.DTOs;

public class OffreCreateDto
{
    [Required]
    [MaxLength(150)]
    public string Titre { get; set; } = string.Empty;
    [Required]
    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;
    public DateOnly DateDebut { get; set; }
    public int Duree { get; set; }
    [Required]
    public string Statut { get; set; } = string.Empty;
    public int IdEntreprise { get; set; }
}

public class OffreUpdateDto
{
    [Required]
    public string Titre { get; set; } = string.Empty;
    [Required]
    public string Description { get; set; } = string.Empty;
    public DateOnly DateDebut { get; set; }
    public int Duree { get; set; }
    [Required]
    public string Statut { get; set; } = string.Empty;
    public int IdEntreprise { get; set; }
}

public class OffreResponseDto
{
    public int IdOffre { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly DateDebut { get; set; }
    public int Duree { get; set; }
    public string Statut { get; set; } = string.Empty;
    public int IdEntreprise { get; set; }
}
