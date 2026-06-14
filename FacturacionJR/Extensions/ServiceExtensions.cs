using FacturacionJR.Exceptions;
using FacturacionJR.Model.Dto;
using Microsoft.AspNetCore.Diagnostics;

namespace FacturacionJR.Extensions
{
    public static class ServiceExtensions
    {
        /// <summary>
        /// Adds a middleware to your web application pipeline that catches all thrown exceptions.
        /// </summary>
        /// <param name="app"></param>
        public static void ConfigureExceptionHandler(this IApplicationBuilder app)
        {
            app.UseExceptionHandler(appError =>
            {
                appError.Run(async context =>
                {
                    context.Response.ContentType = "application/json";

                    var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                    if (contextFeature != null)
                    {
                        if (contextFeature.Error is NotFoundException notFoundException)
                        {
                            context.Response.StatusCode = notFoundException.StatusCode;

                            await context.Response.WriteAsync(new ErrorDetails()
                            {
                                StatusCode = notFoundException.StatusCode,
                                Message = notFoundException.Message
                            }.ToString());
                        }
                        else if (contextFeature.Error is BadRequestException badRequestException)
                        {
                            context.Response.StatusCode = badRequestException.StatusCode;

                            await context.Response.WriteAsync(new ErrorDetails()
                            {
                                StatusCode = badRequestException.StatusCode,
                                Message = badRequestException.Message
                            }.ToString());
                        }
                        else
                            await context.Response.WriteAsync(new ErrorDetails()
                            {
                                StatusCode = context.Response.StatusCode,
                                Message = contextFeature.Error.Message
                            }.ToString());
                    }
                });
            });
        }
    }
}