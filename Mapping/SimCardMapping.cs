using System;
using System.ComponentModel.DataAnnotations;
using CustomerCRUDproject.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.VisualBasic;
using static CustomerCRUDproject.DTOs.SimCardDtos;

namespace CustomerCRUDproject.Mapping
{
    public static class SimCardMappingExtensions
    {
        public static SimCardResponseDto ToDto(this SimCard simCard)
        {
            if (simCard == null) return null!;

            return new SimCardResponseDto
            {
                ICCID = simCard.ICCID,
                Id = simCard.Id,
                IMSI = simCard.IMSI,
                SIMType = simCard.SIMType,
                CreatedAt = simCard.CreatedAt,
                UpdatedAt = simCard.UpdatedAt,
                SubscriptionId = simCard.SubscriptionId

            };
        }

        public static SimCard ToNewModel(this SimCardRequestDto dto, string generatedImsi, string simType = "Physical")
        {
            if (dto == null) return null!;

            return new SimCard
            {
                SubscriptionId = dto.SubscriptionId,
                ICCID = dto.ICCID,
                IMSI = generatedImsi,
                SIMType = simType,       
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
        }
    }
}
