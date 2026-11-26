using Microsoft.AspNetCore.Mvc;

namespace DEPI_Session4_WebApi.Error
{
    public static class ExceptionProblemDetailsFactory
    {
        // in Development we show the real error, in Production a general message only
        public static ProblemDetails Create(Exception exception, HttpContext context, IHostEnvironment environment)
        {
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Something went wrong on the server.",
                Instance = context.Request.Path,
                Detail = environment.IsDevelopment() ? exception.Message : "Please try again later."
            };
            problem.Extensions["traceId"] = context.TraceIdentifier;
            return problem;
        }
    }
}
