using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Data;
using CustomerCRUDproject.Mapping;
using CustomerCRUDproject.Services;

namespace CustomerCRUDproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicePlanController : ControllerBase
    {
        private readonly IServicePlanService _servicePlan;

        public ServicePlanController(IServicePlanService servicePlan)
        {
            _servicePlan = servicePlan;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServicePlanDto>>> GetAllPlansAsync()
        {
            var plans = await _servicePlan.GetAllPlansAsync();
            if (plans == null || !plans.Any())
            {
                return NotFound(new { message = "No service plans found." });
            }

            return Ok(plans);
        }
        [HttpGet("{id}")]
        public Task<ServicePlanDto?> GetPlanByIdAsync(int id)
        {
            var plan = _servicePlan.GetPlanByIdAsync(id);
            if (plan == null)
            {
                throw new ArgumentException($"Service plan with ID {id} does not exist.");
            }
            return plan;
        }
    }
}
