using System.Net;
using System.Text.Json;
using Bmg.Contratacao.CrossCutting.Exceptions;
using FluentValidation;

namespace Bmg.Contratacao.Api.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse();

        switch (exception)
        {
            case ParametroObrigatorioException ex:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = ex.Message;
                response.Details = "Erro de validação de parâmetros obrigatórios";
                response.Type = "ValidationError";
                break;

            case ValidationException ex:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = string.Join("; ", ex.Errors.Select(e => e.ErrorMessage));
                response.Details = "Erro de validação do FluentValidation";
                response.Type = "ValidationError";
                response.ValidationErrors = ex.Errors.Select(e => new ValidationError
                {
                    Field = e.PropertyName,
                    Message = e.ErrorMessage
                }).ToList();
                break;

            case InvalidOperationException ex:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = ex.Message;
                response.Details = "Operação inválida";
                response.Type = "BusinessRuleError";
                break;

            case ArgumentException ex:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = ex.Message;
                response.Details = "Argumento inválido";
                response.Type = "ArgumentError";
                break;

            case HttpRequestException ex:
                response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                response.Message = "Erro de comunicação com serviço externo";
                response.Details = ex.Message;
                response.Type = "ExternalServiceError";
                break;

            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response.Message = "Erro interno do servidor";
                response.Details = exception.Message;
                response.Type = "InternalServerError";
                break;
        }

        context.Response.StatusCode = response.StatusCode;

        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        });

        await context.Response.WriteAsync(jsonResponse);
    }
}

public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public List<ValidationError>? ValidationErrors { get; set; }
}

public class ValidationError
{
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}