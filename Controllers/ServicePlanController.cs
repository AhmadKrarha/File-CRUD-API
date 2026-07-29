using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Data;
using CustomerCRUDproject.Mapping;
using CustomerCRUDproject.Services;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace CustomerCRUDproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicePlanController : ControllerBase
    {
        private readonly IServicePlanService _servicePlan;
        private readonly IDistributedCache _cache;

        public ServicePlanController(IServicePlanService servicePlan,IDistributedCache cache)
        {
            _servicePlan = servicePlan;
            _cache = cache;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServicePlanDto>>> GetAllPlansAsync()
        {
            const string cacheKey = "all_service_plans";

            // 1. CACHE HIT CHECK
            var cachedPlansJson = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cachedPlansJson))
            {
                var plansFromCache = JsonSerializer.Deserialize<IEnumerable<ServicePlanDto>>(cachedPlansJson);
                if (plansFromCache != null)
                {
                    return Ok(plansFromCache);
                }
            }

            // 2. CACHE MISS -> Fetch from Database Service
            var plans = await _servicePlan.GetAllPlansAsync();

            if (plans == null || !plans.Any())
            {
                return NotFound(new { message = "No service plans found." });
            }

            // 3. WRITE BACK TO REDIS (The Missing Step)
            var serializedPlans = JsonSerializer.Serialize(plans);

            var cacheOptions = new DistributedCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(10))
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

            await _cache.SetStringAsync(cacheKey, serializedPlans, cacheOptions);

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
