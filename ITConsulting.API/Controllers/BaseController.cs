using ITConsulting.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ITConsulting.API.Controllers
{
    [Controller]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class BaseController : ControllerBase
    {
        public ResultArgs resultArgs = new();

        public BaseController()
        {
        }
        /// <summary>
        /// To Return the appropriate API response from result Args
        /// </summary>
        /// <param name="resultArgs">result Args from services</param>
        /// <returns>IActionResult</returns>
        [ApiExplorerSettings(IgnoreApi = true)] // Exclude from Swagger
        public IActionResult ApiResultArgs(ResultArgs resultArgs)
        {
            if (resultArgs == null)
            {
                return BadRequest();
            }
            else
            {
                if (resultArgs.StatusCode == StatusCodes.Status200OK || resultArgs.StatusCode == -99 || resultArgs.StatusCode == -98 || resultArgs.StatusCode == 208 || resultArgs.StatusCode == 203)
                {
                    return Ok(resultArgs);
                }
                if (resultArgs.StatusCode == StatusCodes.Status201Created)
                {
                    return StatusCode(StatusCodes.Status201Created, resultArgs);
                }
                if (resultArgs.StatusCode == StatusCodes.Status202Accepted)
                {
                    return StatusCode(StatusCodes.Status202Accepted, resultArgs);
                }
                else if (resultArgs.StatusCode == StatusCodes.Status204NoContent)
                {
                    return NoContent();
                }
                else if (resultArgs.StatusCode == StatusCodes.Status206PartialContent)
                {
                    return StatusCode(StatusCodes.Status206PartialContent, resultArgs);
                }
                else if (resultArgs.StatusCode == StatusCodes.Status500InternalServerError)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, resultArgs);
                }
                else if (resultArgs.StatusCode == StatusCodes.Status409Conflict)
                {
                    return StatusCode(StatusCodes.Status409Conflict, resultArgs);
                }
                else
                {
                    return BadRequest(resultArgs);
                }
            }
        }
    }
}
