using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using CustomerCRUDproject.Services;
using static CustomerCRUDproject.DTOs.SubscriptionDtos;

namespace CustomerCRUDproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubscriptionResponseDto>>> GetAll()
        {
            var subscriptions = await _subscriptionService.GetAllAsync();
            return Ok(subscriptions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SubscriptionResponseDto>> GetById(int id)
        {
            var subscription = await _subscriptionService.GetByIdAsync(id);
            if (subscription == null)
            {
                return NotFound(new { message = $"Subscription with ID {id} not found." });
            }
            return Ok(subscription);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<SubscriptionResponseDto>>> GetByCustomerId(int customerId)
        {
            var subscriptions = await _subscriptionService.GetByCustomerIdAsync(customerId);
            return Ok(subscriptions);
        }

        [HttpPost]
        public async Task<ActionResult<SubscriptionResponseDto>> Create([FromBody] SubscriptionRequestDto dto)
        {
            try
            {
                var createdSub = await _subscriptionService.CreateAsync(dto);
                if (createdSub == null)
                {
                    return BadRequest(new { message = "Failed to create subscription." });
                }
                return CreatedAtAction(nameof(GetById), new { id = createdSub.Id }, createdSub);
            }
            catch (System.ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SubscriptionRequestDto dto)
        {
            try
            {
                var updatedSub = await _subscriptionService.UpdateAsync(id, dto);
                if (updatedSub == null)
                {
                    return NotFound(new { message = $"Subscription with ID {id} not found." });
                }
                return NoContent();
            }
            catch (System.ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _subscriptionService.SoftDeleteAsync(id);
            if (!success)
            {
                return NotFound(new { message = $"Subscription with ID {id} not found." });
            }
            return NoContent();
        }
    }
}
