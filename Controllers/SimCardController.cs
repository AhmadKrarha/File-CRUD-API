using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using CustomerCRUDproject.Services;
using static CustomerCRUDproject.DTOs.SimCardDtos;

namespace CustomerCRUDproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SimCardController : ControllerBase
    {
        private readonly ISimCardService _simCardService;

        public SimCardController(ISimCardService simCardService)
        {
            _simCardService = simCardService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SimCardResponseDto>> GetById(int id)
        {
            var simCard = await _simCardService.GetByIdAsync(id);
            if (simCard == null)
            {
                return NotFound(new { message = $"SIM Card with ID {id} not found." });
            }
            return Ok(simCard);
        }

        [HttpGet("iccid/{iccid}")]
        public async Task<ActionResult<SimCardResponseDto>> GetByIccid(string iccid)
        {
            var simCard = await _simCardService.GetByIccidAsync(iccid);
            if (simCard == null)
            {
                return NotFound(new { message = $"SIM Card with ICCID '{iccid}' not found." });
            }
            return Ok(simCard);
        }

        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<SimCardResponseDto>>> GetAllAvailable()
        {
            var availableSims = await _simCardService.GetAllAvailableAsync();
            return Ok(availableSims);
        }

        [HttpPost("register")]
        public async Task<ActionResult<SimCardResponseDto>> Register([FromBody] SimCardRequestDto dto)
        {
            try
            {
                var registeredSim = await _simCardService.RegisterInventoryAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = registeredSim.Id }, registeredSim);
            }
            catch (System.ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{simId}/assign/{subscriptionId}")]
        public async Task<IActionResult> AssignToSubscription(int simId, int subscriptionId)
        {
            var success = await _simCardService.AssignToSubscriptionAsync(simId, subscriptionId);
            if (!success)
            {
                return BadRequest(new { message = "Failed to assign SIM card. Please check if the SIM and Subscription exist, or if either is already associated with another active record." });
            }
            return NoContent();
        }

        [HttpPost("{simId}/release")]
        public async Task<IActionResult> DeactivateAndRelease(int simId)
        {
            var success = await _simCardService.DeactivateAndReleaseAsync(simId);
            if (!success)
            {
                return NotFound(new { message = $"SIM Card with ID {simId} not found." });
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _simCardService.SoftDeleteAsync(id);
            if (!success)
            {
                return NotFound(new { message = $"SIM Card with ID {id} not found." });
            }
            return NoContent();
        }
    }
}
