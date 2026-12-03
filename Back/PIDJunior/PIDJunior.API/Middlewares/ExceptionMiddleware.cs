using PIDJunior.BLL.Exceptions;
using System.Text.Json;

namespace PIDJunior.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _requestDelegate;

        public ExceptionMiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _requestDelegate(context);
            }
            catch (Exception ex)
            {
                await HandleException(context, ex);
            }
        }

        private async Task HandleException(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            switch(ex)
            {
                case PIDJuniorException e:
                    await SendResponse(context, e);
                    break;

                case Exception e:
                    context.Response.StatusCode = 500;

                    var response = new
                    {
                        message = ex.Message,
                    };

                    string jsonResponse = JsonSerializer.Serialize(response);

                    await context.Response.WriteAsync(jsonResponse);
                    break;

                default:
                    throw new Exception("Last stand");
            }
        }

        private async Task SendResponse(HttpContext context, PIDJuniorException ex)
        {
            context.Response.StatusCode = ex.StatusCode;

            var response = new
            {
                content = ex.Content,
            };

            string jsonResponse = JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
