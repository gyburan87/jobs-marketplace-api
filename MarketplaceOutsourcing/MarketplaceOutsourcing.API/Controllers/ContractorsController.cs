using Microsoft.AspNetCore.Mvc;
using MarketplaceOutsourcing.Core.DTOs;
using MarketplaceOutsourcing.Core.Services;

namespace MarketplaceOutsourcing.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractorsController : ControllerBase
    {
        private readonly IContractorService _service;
        private readonly ILogger<ContractorsController> _logger;

        public ContractorsController(IContractorService service, ILogger<ContractorsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get a contractor by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ContractorDTO>> GetContractor(int id)
        {
            try
            {
                var contractor = await _service.GetContractorAsync(id);
                if (contractor == null)
                    return NotFound($"Contractor with ID {id} not found.");

                return Ok(contractor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving contractor with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all contractors
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContractorDTO>>> GetAllContractors()
        {
            try
            {
                var contractors = await _service.GetAllContractorsAsync();
                return Ok(contractors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all contractors");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Search contractors by name (partial match)
        /// </summary>
        [HttpGet("search/{namePart}")]
        public async Task<ActionResult<IEnumerable<ContractorDTO>>> SearchByName(string namePart)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(namePart))
                    return BadRequest("Name part cannot be empty.");

                var contractors = await _service.SearchContractorsByNameAsync(namePart);
                return Ok(contractors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error searching contractors by name: {namePart}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create a new contractor
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ContractorDTO>> CreateContractor(CreateContractorDTO dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                    return BadRequest("Name is required.");

                if (dto.Rating < 0 || dto.Rating > 5)
                    return BadRequest("Rating must be between 0 and 5.");

                var contractor = await _service.CreateContractorAsync(dto);
                return CreatedAtAction(nameof(GetContractor), new { id = contractor.Id }, contractor);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating contractor");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update an existing contractor
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ContractorDTO>> UpdateContractor(int id, CreateContractorDTO dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                    return BadRequest("Name is required.");

                if (dto.Rating < 0 || dto.Rating > 5)
                    return BadRequest("Rating must be between 0 and 5.");

                var contractor = await _service.UpdateContractorAsync(id, dto);
                return Ok(contractor);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating contractor with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete a contractor
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContractor(int id)
        {
            try
            {
                await _service.DeleteContractorAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting contractor with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
