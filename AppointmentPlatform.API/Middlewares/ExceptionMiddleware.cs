using AppointmentPlatform.API.DTOs.Common;
using System.Net;
using System.Text.Json;

namespace AppointmentPlatform.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = ApiResponse<string>.FailResponse(ex.Message);

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response));
            }
        }
    }
}