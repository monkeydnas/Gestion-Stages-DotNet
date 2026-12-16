using System.ComponentModel.DataAnnotations;

namespace GestionStageEtudiant.API.DTOs;

public class EntrepriseCreateDto
{
    [Required]
    [MaxLength(150)]
    public string Nom { get; set; } = string.Empty;
    [Required]
    public string Adresse { get; set; } = string.Empty;
    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Telephone { get; set; } = string.Empty;
}

public class EntrepriseUpdateDto
{
    [Required]
    public string Nom { get; set; } = string.Empty;
    [Required]
    public string Adresse { get; set; } = string.Empty;
    [Required]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Telephone { get; set; } = string.Empty;
}

public class EntrepriseResponseDto
{
    public int IdEntreprise { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
}
