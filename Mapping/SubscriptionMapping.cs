using System;
using CustomerCRUDproject.Models;
using static CustomerCRUDproject.DTOs.SubscriptionDtos;

namespace CustomerCRUDproject.Mapping
{
    public static class SubscriptionMappingExtensions
    {
        public static SubscriptionResponseDto ToDto(this Subscription subscription)
        {
            if (subscription == null) return null!;

            return new SubscriptionResponseDto
            {
                Id = subscription.Id,
                CustomerId = subscription.CustomerId,
                MSISDN = subscription.MSISDN,
                PlanId = subscription.PlanId,
                ActivationDate = subscription.ActivationDate,
                LineStatus = subscription.LineStatus,
                CreatedAt = subscription.CreatedAt,
                UpdatedAt = subscription.UpdatedAt
            };
        }

        public static Subscription ToNewModel(this SubscriptionRequestDto dto)
        {
            if (dto == null) return null!;

            return new Subscription
            {
                CustomerId = dto.CustomerId,
                MSISDN = dto.MSISDN,
                PlanId = dto.PlanId,
                ActivationDate = dto.ActivationDate,
                LineStatus = dto.LineStatus,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
        }

        public static void UpdateExistingModel(this SubscriptionRequestDto dto, Subscription existingSubscription)
        {
            if (dto == null || existingSubscription == null) return;

            existingSubscription.CustomerId = dto.CustomerId;
            existingSubscription.MSISDN = dto.MSISDN;
            existingSubscription.PlanId = dto.PlanId;
            existingSubscription.ActivationDate = dto.ActivationDate;
            existingSubscription.LineStatus = dto.LineStatus;
            existingSubscription.UpdatedAt = DateTime.UtcNow;
        }
    }
}
