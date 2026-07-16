using System.Collections.Generic;
using System.Threading.Tasks;
using static CustomerCRUDproject.DTOs.SubscriptionDtos;

namespace CustomerCRUDproject.Services
{
    public interface ISubscriptionService
    {
        Task<IEnumerable<SubscriptionResponseDto>> GetAllAsync();
        Task<SubscriptionResponseDto?> GetByIdAsync(int id);
        Task<IEnumerable<SubscriptionResponseDto>> GetByCustomerIdAsync(int customerId);
        Task<SubscriptionResponseDto?> CreateAsync(SubscriptionRequestDto dto);
        Task<SubscriptionResponseDto?> UpdateAsync(int id, SubscriptionRequestDto dto);
        Task<bool> SoftDeleteAsync(int id);
    }
}
