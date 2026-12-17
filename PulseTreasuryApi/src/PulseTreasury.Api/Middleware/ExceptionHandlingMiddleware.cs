using Microsoft.AspNetCore.Mvc;

using PulseTreasury.Domain.Exceptions;

using System.Linq.Expressions;
using System.Net;

namespace PulseTreasury.Api.Middleware
{
    public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (KeyNotFoundException ex)
            {
                logger.LogWarning(ex, "Ressource introuvable.");
                await WriteProblemDetailsAsync(
                    context,
                    HttpStatusCode.NotFound,
                    "Ressource introuvable",
                    ex.Message);
            }
            catch (DomainException ex)
            {
                logger.LogWarning(ex, "Violation de règle métier.");
                await WriteProblemDetailsAsync(
                    context,
                    HttpStatusCode.BadRequest,
                    "Règle métier non respectée",
                    ex.Message);
            }
            catch (ArgumentException ex)
            {
                logger.LogWarning(ex, "Paramètre invalide.");
                await WriteProblemDetailsAsync(
                    context,
                    HttpStatusCode.BadRequest,
                    "Requête invalide",
                    ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur interne inattendue.");
                await WriteProblemDetailsAsync(
                    context,
                    HttpStatusCode.InternalServerError,
                    "Erreur interne du serveur",
                    "Une erreur inattendue s'est produite.");
            }

        }

        private static Task WriteProblemDetailsAsync(
            HttpContext context,
            HttpStatusCode statusCode,
            string title,
            string detail)
        {
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = (int)statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };
            return context.Response.WriteAsJsonAsync(problem);
        }
    }
}
