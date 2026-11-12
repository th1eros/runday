using System.Net;
using Microsoft.AspNetCore.Mvc;
using Runday.Domain.Exceptions;

namespace Runday.Api.Middlewares;

public class ExceptionHandlingMiddleware {
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context) {
        try { await _next(context); }
        catch (Exception ex) {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = ex switch {
                NotFoundException => (int)HttpStatusCode.NotFound,
                _ => (int)HttpStatusCode.InternalServerError
            };
            await context.Response.WriteAsJsonAsync(new ProblemDetails {
                Status = context.Response.StatusCode,
                Title = ex is NotFoundException ? "Não encontrado" : "Erro interno",
                Detail = ex.Message
            });
        }
    }
}