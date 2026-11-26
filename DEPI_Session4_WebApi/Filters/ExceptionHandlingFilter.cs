using DEPI_Session4_WebApi.Error;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DEPI_Session4_WebApi.Filters
{
    // catches errors inside MVC actions only, the middleware stays as a fallback for the rest
    public class ExceptionHandlingFilter(ILogger<ExceptionHandlingFilter> logger, IHostEnvironment environment) : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.ExceptionHandled)
                return;

            logger.LogError(context.Exception, "Exception in action {Action} for request {TraceId}",
                context.ActionDescriptor.DisplayName, context.HttpContext.TraceIdentifier);

            var problem = ExceptionProblemDetailsFactory.Create(context.Exception, context.HttpContext, environment);
            var result = new ObjectResult(problem) { StatusCode = StatusCodes.Status500InternalServerError };
            result.ContentTypes.Add("application/problem+json");

            context.Result = result;
            context.ExceptionHandled = true;
        }
    }
}
