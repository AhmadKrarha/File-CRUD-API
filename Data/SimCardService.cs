using Microsoft.EntityFrameworkCore;
using CustomerCRUDproject.Services;
using CustomerCRUDproject.Mapping;
using static CustomerCRUDproject.DTOs.SimCardDtos;

namespace CustomerCRUDproject.Data
{
    public class SimCardService : ISimCardService
    {
        private readonly ApplicationDbContext _context;

        public SimCardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SimCardResponseDto?> GetByIdAsync(int id)
        {
            var simCard = await _context.SimCards
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

            return simCard?.ToDto();
        }

        public async Task<SimCardResponseDto?> GetByIccidAsync(string iccid)
        {
            var simCard = await _context.SimCards
                .FirstOrDefaultAsync(s => s.ICCID == iccid && !s.IsDeleted);

            return simCard?.ToDto();
        }

        public async Task<IEnumerable<SimCardResponseDto>> GetAllAvailableAsync()
        {
            var sims = await _context.SimCards
                .Where(s => s.SubscriptionId == null && !s.IsDeleted)
                .ToListAsync();

            return sims.Select(s => s.ToDto());
        }

        public async Task<SimCardResponseDto> RegisterInventoryAsync(SimCardRequestDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            var existingSim = await _context.SimCards
                .FirstOrDefaultAsync(s => s.ICCID == dto.ICCID && !s.IsDeleted);

            if (existingSim != null)
            {
                throw new InvalidOperationException($"SIM Card with ICCID '{dto.ICCID}' is already registered in inventory.");
            }

            var simCard = dto.ToNewModel(dto.IMSI, dto.SIMType);
            await _context.SimCards.AddAsync(simCard);
            await _context.SaveChangesAsync();

            return simCard.ToDto();
        }

        public async Task<bool> AssignToSubscriptionAsync(int simId, int subscriptionId) 
        {
            var simCard = await _context.SimCards
                .FirstOrDefaultAsync(s => s.Id == simId && !s.IsDeleted);

            if (simCard == null)
            {
                return false;
            }

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(sub => sub.Id == subscriptionId && !sub.IsDeleted);

            if (subscription == null)
            {
                return false;
            }


            if (simCard.SubscriptionId != null && simCard.SubscriptionId != subscriptionId)
            {
                return false;
            }

            var existingSimForSub = await _context.SimCards
                .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId && s.Id != simId && !s.IsDeleted);

            if (existingSimForSub != null)
            {
                return false;
            }

            simCard.SubscriptionId = subscriptionId;
            simCard.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateAndReleaseAsync(int simId)
        {
            var simCard = await _context.SimCards
                .FirstOrDefaultAsync(s => s.Id == simId && !s.IsDeleted);

            if (simCard == null)
            {
                return false;
            }

            simCard.SubscriptionId = null;
            simCard.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var simCard = await _context.SimCards
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

            if (simCard == null)
            {
                return false;
            }

            simCard.IsDeleted = true;
            simCard.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
