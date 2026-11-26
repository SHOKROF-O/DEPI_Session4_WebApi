using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace DEPI_Session4_WebApi.Filters
{
    // async filter: wraps the action and measures its time only (not the whole request)
    public class ActionTimingFilter(ILogger<ActionTimingFilter> logger) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                await next();
            }
            finally
            {
                stopwatch.Stop();
                logger.LogInformation("Action {Action} took {Elapsed} ms",
                    context.ActionDescriptor.DisplayName, stopwatch.Elapsed.TotalMilliseconds);
            }
        }
    }
}
