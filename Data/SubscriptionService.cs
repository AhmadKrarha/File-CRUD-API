using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CustomerCRUDproject.Models;
using CustomerCRUDproject.Services;
using CustomerCRUDproject.Mapping;
using CustomerCRUDproject.Messaging;
using static CustomerCRUDproject.DTOs.SubscriptionDtos;

namespace CustomerCRUDproject.Data
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IRabbitMqPublisher _publisher;

        public SubscriptionService(ApplicationDbContext context, IRabbitMqPublisher publisher)
        {
            _context = context;
            _publisher = publisher;
        }

        public async Task<IEnumerable<SubscriptionResponseDto>> GetAllAsync()
        {
            var subscriptions = await _context.Subscriptions
                .Where(s => !s.IsDeleted)
                .ToListAsync();

            return subscriptions.Select(s => s.ToDto());
        }

        public async Task<SubscriptionResponseDto?> GetByIdAsync(int id)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

            return subscription?.ToDto();
        }

        public async Task<IEnumerable<SubscriptionResponseDto>> GetByCustomerIdAsync(int customerId)
        {
            var subscriptions = await _context.Subscriptions
                .Where(s => s.CustomerId == customerId && !s.IsDeleted)
                .ToListAsync();

            return subscriptions.Select(s => s.ToDto());
        }

        public async Task<SubscriptionResponseDto?> CreateAsync(SubscriptionRequestDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            var customerExists = await _context.Customers
                .AnyAsync(c => c.Id == dto.CustomerId && !c.IsDeleted);

            if (!customerExists)
            {
                throw new ArgumentException($"Customer with ID {dto.CustomerId} does not exist.");
            }

            // Validate Service Plan exists and is not deleted
            var planExists = await _context.ServicePlans
                .AnyAsync(p => p.Id == dto.PlanId && !p.IsDeleted);

            if (!planExists)
            {
                throw new ArgumentException($"Service Plan with ID {dto.PlanId} does not exist.");
            }

            var subscription = dto.ToNewModel();
            await _context.Subscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();

            try
            {
                _publisher.Publish(new CrmEventMessage
                {
                    Event = "SubscriptionCreated",
                    EntityType = "Subscription",
                    EntityId = subscription.Id,
                    Data = new Dictionary<string, object>
                    {
                        { "CustomerId", subscription.CustomerId },
                        { "MSISDN", subscription.MSISDN }
                    }
                }, "subscription.created");
            }
            catch (Exception)
            {
                // Ignore publishing errors
            }

            return subscription.ToDto();
        }

        public async Task<SubscriptionResponseDto?> UpdateAsync(int id, SubscriptionRequestDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

            if (subscription == null)
            {
                return null;
            }

            // Validate Customer exists and is not deleted
            var customerExists = await _context.Customers
                .AnyAsync(c => c.Id == dto.CustomerId && !c.IsDeleted);

            if (!customerExists)
            {
                throw new ArgumentException($"Customer with ID {dto.CustomerId} does not exist.");
            }

            // Validate Service Plan exists and is not deleted
            var planExists = await _context.ServicePlans
                .AnyAsync(p => p.Id == dto.PlanId && !p.IsDeleted);

            if (!planExists)
            {
                throw new ArgumentException($"Service Plan with ID {dto.PlanId} does not exist.");
            }

            dto.UpdateExistingModel(subscription);
            await _context.SaveChangesAsync();

            return subscription.ToDto();
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

            if (subscription == null)
            {
                return false;
            }

            subscription.IsDeleted = true;
            subscription.LineStatus = "Terminated";
            subscription.UpdatedAt = DateTime.UtcNow;

            var associatedSim = await _context.SimCards
                .FirstOrDefaultAsync(sc => sc.SubscriptionId == id && !sc.IsDeleted);

            if (associatedSim != null)
            {
                associatedSim.SubscriptionId = null;
                associatedSim.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            try
            {
                _publisher.Publish(new CrmEventMessage
                {
                    Event = "SubscriptionTerminated",
                    EntityType = "Subscription",
                    EntityId = subscription.Id
                }, "subscription.terminated");
            }
            catch (Exception)
            {
                // Ignore publishing errors
            }

            return true;
        }
    }
}
