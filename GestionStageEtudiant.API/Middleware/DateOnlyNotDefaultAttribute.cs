using System.ComponentModel.DataAnnotations;

namespace GestionStageEtudiant.API.Middleware;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class DateOnlyNotDefaultAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is DateOnly date && date != default;
}
