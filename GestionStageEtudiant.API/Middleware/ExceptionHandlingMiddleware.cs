using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStageEtudiant.API.Middleware;

/// <summary>Centralise les erreurs inattendues et renvoie des réponses HTTP cohérentes.</summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Erreur lors de l'enregistrement en base de données.");
            await WriteProblemAsync(context, StatusCodes.Status409Conflict,
                "Conflit de données", "L'opération est impossible : une donnée liée existe déjà ou une relation est invalide.");
        }
        catch (ArgumentException ex)
        {
            _logger.LogInformation(ex, "Paramètre invalide dans la requête.");
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest,
                "Requête invalide", "Un ou plusieurs paramètres fournis sont invalides.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Une erreur non gérée est survenue.");
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError,
                "Erreur interne", "Une erreur inattendue est survenue. Réessayez plus tard.");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, int status, string title, string detail)
    {
        if (context.Response.HasStarted) throw new InvalidOperationException("La réponse HTTP a déjà commencé.");
        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = context.TraceIdentifier;
        await context.Response.WriteAsJsonAsync(problem);
    }
}
