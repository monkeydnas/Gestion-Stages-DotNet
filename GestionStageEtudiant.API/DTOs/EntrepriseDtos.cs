using System.ComponentModel.DataAnnotations;
using GestionStageEtudiant.API.Middleware;

namespace GestionStageEtudiant.API.DTOs;

public class EntrepriseCreateDto
{
    [Required]
    [MaxLength(150)]
    public string Nom { get; set; } = string.Empty;
    [Required]
    [MaxLength(255)]
    public string Adresse { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required]
    [MaxLength(20)]
    public string Telephone { get; set; } = string.Empty;
}

public class EntrepriseUpdateDto
{
    [Required]
    [MaxLength(150)]
    public string Nom { get; set; } = string.Empty;
    [Required]
    [MaxLength(255)]
    public string Adresse { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required]
    [MaxLength(20)]
    public string Telephone { get; set; } = string.Empty;
}

public class EntrepriseResponseDto
{
    [Range(1, int.MaxValue, ErrorMessage = "IdEntreprise doit être supérieur à 0.")]
    public int IdEntreprise { get; set; }
    [MaxLength(150)]
    public string Nom { get; set; } = string.Empty;
    [MaxLength(255)]
    public string Adresse { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    [MaxLength(20)]
    public string Telephone { get; set; } = string.Empty;
}
