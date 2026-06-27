using Microsoft.AspNetCore.Mvc;
using MarketplaceOutsourcing.Core.DTOs;
using MarketplaceOutsourcing.Core.Services;

namespace MarketplaceOutsourcing.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobOffersController : ControllerBase
    {
        private readonly IJobOfferService _service;
        private readonly ILogger<JobOffersController> _logger;

        public JobOffersController(IJobOfferService service, ILogger<JobOffersController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get a job offer by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<JobOfferDTO>> GetJobOffer(int id)
        {
            try
            {
                var offer = await _service.GetJobOfferAsync(id);
                if (offer == null)
                    return NotFound($"JobOffer with ID {id} not found.");

                return Ok(offer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving job offer with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all job offers
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobOfferDTO>>> GetAllJobOffers()
        {
            try
            {
                var offers = await _service.GetAllJobOffersAsync();
                return Ok(offers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all job offers");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all offers for a specific job
        /// </summary>
        [HttpGet("job/{jobId}")]
        public async Task<ActionResult<IEnumerable<JobOfferDTO>>> GetOffersByJob(int jobId)
        {
            try
            {
                var offers = await _service.GetOffersByJobAsync(jobId);
                return Ok(offers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving offers for job {jobId}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all offers made by a specific contractor
        /// </summary>
        [HttpGet("contractor/{contractorId}")]
        public async Task<ActionResult<IEnumerable<JobOfferDTO>>> GetOffersByContractor(int contractorId)
        {
            try
            {
                var offers = await _service.GetOffersByContractorAsync(contractorId);
                return Ok(offers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving offers from contractor {contractorId}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create a new job offer
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<JobOfferDTO>> CreateJobOffer(CreateJobOfferDTO dto)
        {
            try
            {
                if (dto.JobId <= 0)
                    return BadRequest("JobId must be positive.");

                if (dto.ContractorId <= 0)
                    return BadRequest("ContractorId must be positive.");

                if (dto.Price <= 0)
                    return BadRequest("Price must be positive.");

                var offer = await _service.CreateJobOfferAsync(dto);
                return CreatedAtAction(nameof(GetJobOffer), new { id = offer.Id }, offer);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating job offer");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete a job offer
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJobOffer(int id)
        {
            try
            {
                await _service.DeleteJobOfferAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting job offer with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
