using System.Net;
using ECommerceApi.Responses;

namespace ECommerceApi.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public ExceptionHandlingMiddleware( RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                 await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            _logger.LogError(ex,"Se ha producido una Exception No controlada");
            context.Response.ContentType = "application/json";


            var statusCode = ex switch
            {
                KeyNotFoundException => HttpStatusCode.NotFound,
                ArgumentException => HttpStatusCode.BadRequest,
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                _ => HttpStatusCode.InternalServerError

            };

            context.Response.StatusCode = (int)statusCode;
            var response = new ApiErrorResponse
            {
                StatusCode = context.Response.StatusCode,
                Message = statusCode switch
                {
                    HttpStatusCode.NotFound => "El Recurso Solicitado no se a encontrado",
                    HttpStatusCode.BadRequest => "La solicitud no es valida",
                    HttpStatusCode.Unauthorized => "No tiene autorizaciòn para realizar esta acción",
                    _ => "Se ha producido un error inesperado"
                },
                Details = _environment.IsDevelopment() ? ex.Message : null
            };
           
            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
