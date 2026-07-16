using System.Collections.Generic;
using System.Threading.Tasks;
using static CustomerCRUDproject.DTOs.SimCardDtos;

namespace CustomerCRUDproject.Services
{
    public interface ISimCardService
    {
        Task<SimCardResponseDto?> GetByIdAsync(int id);
        Task<SimCardResponseDto?> GetByIccidAsync(string iccid);
        Task<IEnumerable<SimCardResponseDto>> GetAllAvailableAsync();
        Task<SimCardResponseDto> RegisterInventoryAsync(SimCardRequestDto dto);
        Task<bool> AssignToSubscriptionAsync(int simId, int subscriptionId);
        Task<bool> DeactivateAndReleaseAsync(int simId);
        Task<bool> SoftDeleteAsync(int id);
    }
}
