using System.Net;
using Company.Logger;
using Company.Models.ErrorModels;
using Microsoft.AspNetCore.Diagnostics;

namespace Company.Extentions
{
    public static class ExceptionMiddlewareExtenetinos
    {
        public static void ConfigureExceptionHandler(this WebApplication app, ILoggerManager logger)
        {
            app.UseExceptionHandler(appError =>
            appError.Run(async context =>
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "applicaiton/json";
                var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                if (contextFeature != null)
                {
                    context.Response.StatusCode = contextFeature.Error switch
                    {
                        NotFoundExceptions => StatusCodes.Status404NotFound,
                        BadRequestExceptions => StatusCodes.Status400BadRequest,
                        _ => StatusCodes.Status500InternalServerError
                    };

                    logger.LogErr($"Some thing went wrong {contextFeature.Error}");
                    await context.Response.WriteAsync(new ErrorDetails()
                    {
                        statusCode = context.Response.StatusCode,
                        Message = contextFeature.Error.Message
                    }.ToString()); ;
                }
            }));
        }
    }
}
