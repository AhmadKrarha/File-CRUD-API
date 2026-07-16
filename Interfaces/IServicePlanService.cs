using CustomerCRUDproject.DTOs;

namespace CustomerCRUDproject.Services
{
    public interface IServicePlanService
    {
        Task<IEnumerable<ServicePlanDto>> GetAllPlansAsync();
        Task<ServicePlanDto?> GetPlanByIdAsync(int id);
    }
}
