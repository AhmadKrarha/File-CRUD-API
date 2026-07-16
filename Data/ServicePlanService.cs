using Microsoft.EntityFrameworkCore;
using CustomerCRUDproject.Data; 
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Mapping;

namespace CustomerCRUDproject.Services
{
    public class ServicePlanService : IServicePlanService
    {
        private readonly ApplicationDbContext _context;

    public ServicePlanService(ApplicationDbContext context)
    {
        _context = context;
    }
        public async Task<IEnumerable<ServicePlanDto>> GetAllPlansAsync()
        {
            var plans = await _context.ServicePlans
                .Where(p => !p.IsDeleted)
                .ToListAsync();

            return plans.Select(p => p.ToDto());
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