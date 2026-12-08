using System.Net;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace EsportsLeague.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Error de SQL Server (Número {SqlErrorNumber}): {Message}", ex.Number, ex.Message);
            await HandleSqlExceptionAsync(context, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error interno no controlado: {Message}", ex.Message);
            await WriteErrorResponseAsync(
                context,
                HttpStatusCode.InternalServerError,
                "Ha ocurrido un error interno inesperado en el servidor.",
                _env.IsDevelopment() ? ex.Message : null);
        }
    }

    private Task HandleSqlExceptionAsync(HttpContext context, SqlException ex)
    {
        var (statusCode, message) = ex.Number switch
        {
            547 => (HttpStatusCode.Conflict, "Conflicto de integridad referencial o restricción de datos en la base de datos. Verifica que las claves foráneas existan y los valores cumplan las restricciones."),
            2627 or 2601 => (HttpStatusCode.Conflict, "Ya existe un registro con los mismos datos únicos."),
            _ => (HttpStatusCode.InternalServerError, "Error al comunicarse con la base de datos SQL Server.")
        };

        return WriteErrorResponseAsync(
            context,
            statusCode,
            message,
            _env.IsDevelopment() ? ex.Message : null);
    }

    private static async Task WriteErrorResponseAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string message,
        string? detail)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = new
        {
            statusCode = (int)statusCode,
            error = message,
            detail
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
