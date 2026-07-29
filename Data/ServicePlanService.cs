using Microsoft.EntityFrameworkCore;
using CustomerCRUDproject.Data; 
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Mapping;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using CustomerCRUDproject.Models;

namespace CustomerCRUDproject.Services
{
    public class ServicePlanService : IServicePlanService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDistributedCache _cache;

        public ServicePlanService(ApplicationDbContext context ,IDistributedCache cache )
    {
        _context = context;
            _cache = cache;
        }
        public async Task<IEnumerable<ServicePlanDto>> GetAllPlansAsync()
        {
            const string cacheKey = "all_service_plans";

            // 1. CACHE HIT CHECK
            var cachedPlansJson = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedPlansJson))
            {
                var plansFromCache = JsonSerializer.Deserialize<IEnumerable<ServicePlanDto>>(cachedPlansJson);
                if (plansFromCache != null)
                {
                    return plansFromCache ;
                }
            }
            // 2. CACHE MISS -> Fetch from Database Service
            var plans = await _context.ServicePlans
                .Where(p => !p.IsDeleted)
                .ToListAsync();

            if (!plans.Any())
            {
                return Enumerable.Empty<ServicePlanDto>();
            }
            // 3. WRITE BACK TO REDIS 
            var dtos = plans.Select(p => p.ToDto()).ToList();
            var serializedPlans = JsonSerializer.Serialize(dtos);

            var cacheOptions = new DistributedCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(2))
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

            await _cache.SetStringAsync(cacheKey, serializedPlans, cacheOptions);


            return dtos;
        } 
    public async Task<ServicePlanDto?> GetPlanByIdAsync(int id)
    {
        var plan = await _context.ServicePlans
            .Where(p => p.Id == id && !p.IsDeleted)
            .FirstOrDefaultAsync();

        return plan?.ToDto();
    }

    }
}