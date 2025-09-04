using Microsoft.AspNetCore.Mvc;
using VyndTracker.Api.DTOs;
using VyndTracker.Api.Services;
using System.ComponentModel.DataAnnotations;

namespace VyndTracker.Api.Controllers
{
    /// <summary>
    /// Controller for tracker-related operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TrackerController : ControllerBase
    {
        private readonly ITrackerService _trackerService;
        private readonly ILogger<TrackerController> _logger;

        /// <summary>
        /// Initializes a new instance of TrackerController
        /// </summary>
        /// <param name="trackerService">Tracker service instance</param>
        /// <param name="logger">Logger instance</param>
        public TrackerController(ITrackerService trackerService, ILogger<TrackerController> logger)
        {
            _trackerService = trackerService;
            _logger = logger;
        }

        /// <summary>
        /// Gets tracker information by IMEI
        /// </summary>
        /// <param name="imei">IMEI number of the tracker (15 digits)</param>
        /// <returns>Tracker information and status</returns>
        /// <response code="200">Tracker information retrieved successfully</response>
        /// <response code="400">Invalid IMEI format</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("{imei}")]
        [ProducesResponseType(typeof(TrackerResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TrackerResponseDto>> GetTracker(
            [Required]
            [RegularExpression(@"^\d{15}$", ErrorMessage = "IMEI must be exactly 15 digits")]
            string imei)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid IMEI format provided: {Imei}", imei);
                    return BadRequest(ModelState);
                }

                var result = await _trackerService.GetTrackerByImeiAsync(imei);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error retrieving tracker for IMEI: {Imei}", imei);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while retrieving tracker information" });
            }
        }

        /// <summary>
        /// Links a container number to a tracker
        /// </summary>
        /// <param name="request">Container linking request</param>
        /// <returns>Updated tracker information</returns>
        /// <response code="200">Container linked successfully</response>
        /// <response code="400">Invalid request data or tracker already linked</response>
        /// <response code="404">Tracker not found</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("link-container")]
        [ProducesResponseType(typeof(TrackerResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TrackerResponseDto>> LinkContainer([FromBody] LinkContainerRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid container linking request: {@Request}", request);
                    return BadRequest(ModelState);
                }

                var result = await _trackerService.LinkContainerAsync(request);
                return Ok(result);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
            {
                _logger.LogWarning(ex, "Tracker not found for linking request: {@Request}", request);
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("already linked"))
            {
                _logger.LogWarning(ex, "Tracker already linked for request: {@Request}", request);
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument in linking request: {@Request}", request);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error linking container for request: {@Request}", request);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while linking the container" });
            }
        }

        /// <summary>
        /// Validates a container number format
        /// </summary>
        /// <param name="containerNumber">Container number to validate</param>
        /// <returns>Validation result</returns>
        /// <response code="200">Validation result</response>
        [HttpGet("validate-container/{containerNumber}")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public ActionResult ValidateContainerNumber(string containerNumber)
        {
            var isValid = _trackerService.IsValidContainerNumber(containerNumber);
            return Ok(new 
            { 
                containerNumber, 
                isValid, 
                message = isValid ? "Valid container number format" : "Invalid container number format" 
            });
        }
    }
}