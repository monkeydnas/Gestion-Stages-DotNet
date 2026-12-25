using System.ComponentModel.DataAnnotations;
using GestionStageEtudiant.API.Middleware;

namespace GestionStageEtudiant.API.DTOs;

public class EtudiantCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required]
    [MaxLength(255)]
    public string MotDePasse { get; set; } = string.Empty;
}

public class EtudiantUpdateDto
{
    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string MotDePasse { get; set; } = string.Empty;
}

public class EtudiantResponseDto
{
    [Range(1, int.MaxValue, ErrorMessage = "IdEtudiant doit être supérieur à 0.")]
    public int IdEtudiant { get; set; }
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
