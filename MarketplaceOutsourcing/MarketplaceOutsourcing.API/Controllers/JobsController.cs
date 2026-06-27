using Microsoft.AspNetCore.Mvc;
using MarketplaceOutsourcing.Core.DTOs;
using MarketplaceOutsourcing.Core.Services;

namespace MarketplaceOutsourcing.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _service;
        private readonly ILogger<JobsController> _logger;

        public JobsController(IJobService service, ILogger<JobsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get a job by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<JobDTO>> GetJob(int id)
        {
            try
            {
                var job = await _service.GetJobAsync(id);
                if (job == null)
                    return NotFound($"Job with ID {id} not found.");

                return Ok(job);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving job with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all jobs
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobDTO>>> GetAllJobs()
        {
            try
            {
                var jobs = await _service.GetAllJobsAsync();
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all jobs");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get jobs posted by a specific customer
        /// </summary>
        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<JobDTO>>> GetJobsByCustomer(int customerId)
        {
            try
            {
                var jobs = await _service.GetJobsByCustomerAsync(customerId);
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving jobs for customer {customerId}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all available jobs (not yet accepted)
        /// </summary>
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<JobDTO>>> GetAvailableJobs()
        {
            try
            {
                var jobs = await _service.GetAvailableJobsAsync();
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available jobs");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create a new job
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<JobDTO>> CreateJob(CreateJobDTO dto)
        {
            try
            {
                if (dto.CustomerId <= 0)
                    return BadRequest("CustomerId must be positive.");

                if (string.IsNullOrWhiteSpace(dto.Description))
                    return BadRequest("Description is required.");

                if (dto.Budget <= 0)
                    return BadRequest("Budget must be positive.");

                if (dto.DueDate <= dto.StartDate)
                    return BadRequest("DueDate must be after StartDate.");

                var job = await _service.CreateJobAsync(dto);
                return CreatedAtAction(nameof(GetJob), new { id = job.Id }, job);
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
                _logger.LogError(ex, "Error creating job");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update an existing job
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<JobDTO>> UpdateJob(int id, UpdateJobDTO dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Description))
                    return BadRequest("Description is required.");

                if (dto.Budget <= 0)
                    return BadRequest("Budget must be positive.");

                if (dto.DueDate <= dto.StartDate)
                    return BadRequest("DueDate must be after StartDate.");

                var job = await _service.UpdateJobAsync(id, dto);
                return Ok(job);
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
                _logger.LogError(ex, $"Error updating job with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete a job
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            try
            {
                await _service.DeleteJobAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting job with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Accept a job offer for a job
        /// </summary>
        [HttpPost("{jobId}/accept-offer/{jobOfferId}")]
        public async Task<ActionResult<JobDTO>> AcceptJobOffer(int jobId, int jobOfferId)
        {
            try
            {
                var job = await _service.AcceptJobOfferAsync(jobId, jobOfferId);
                return Ok(job);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error accepting job offer {jobOfferId} for job {jobId}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
