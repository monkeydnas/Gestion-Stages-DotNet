using System.ComponentModel.DataAnnotations;

namespace GestionStageEtudiant.API.DTOs;

public class AdministrateurCreateDto
{
    [Required]
    [MaxLength(150)]
    public string Nom { get; set; } = string.Empty;
    [Required]
    public string Prenom { get; set; } = string.Empty;
    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required]
    [MaxLength(255)]
    public string MotDePasse { get; set; } = string.Empty;
}

public class AdministrateurUpdateDto
{
    [Required]
    public string Nom { get; set; } = string.Empty;
    [Required]
    public string Prenom { get; set; } = string.Empty;
    [Required]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string MotDePasse { get; set; } = string.Empty;
}

public class AdministrateurResponseDto
{
    public int IdAdmin { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
