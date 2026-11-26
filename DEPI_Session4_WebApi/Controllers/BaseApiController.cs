using DEPI_Session4_WebApi.Results;
using Microsoft.AspNetCore.Mvc;

namespace DEPI_Session4_WebApi.Controllers
{
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        // turns the Result into the right status code
        protected IActionResult HandleResult(Result result)
        {
            if (result.IsSuccess)
                return Ok(result);

            return result.ErrorType == ErrorType.NotFound
                ? NotFound(result)
                : BadRequest(result);
        }
    }
}
