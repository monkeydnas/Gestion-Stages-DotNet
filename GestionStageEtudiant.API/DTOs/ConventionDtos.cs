using System.ComponentModel.DataAnnotations;

namespace GestionStageEtudiant.API.DTOs;

public class ConventionCreateDto
{
    public DateOnly DateCreation { get; set; }
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    [Required]
    public string Statut { get; set; } = string.Empty;
    public int IdEtudiant { get; set; }
    public int IdAdministrateur { get; set; }
    public int IdEntreprise { get; set; }
}

public class ConventionUpdateDto
{
    public DateOnly DateCreation { get; set; }
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    [Required]
    public string Statut { get; set; } = string.Empty;
    public int IdEtudiant { get; set; }
    public int IdAdministrateur { get; set; }
    public int IdEntreprise { get; set; }
}

public class ConventionResponseDto
{
    public int IdConvention { get; set; }
    public DateOnly DateCreation { get; set; }
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    public string Statut { get; set; } = string.Empty;
    public int IdEtudiant { get; set; }
    public int IdAdministrateur { get; set; }
    public int IdEntreprise { get; set; }
}
