using System;
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Models;

namespace CustomerCRUDproject.Mapping
{
    public static class ServicePlanMappingExtensions
    {

        public static ServicePlanDto ToDto(this ServicePlan plan)
        {
            if (plan == null) return null!;

            return new ServicePlanDto
            {
                Id = plan.Id,
                Name = plan.PlanName,
                Price = plan.Price,
                DataQuotaGB = plan.DataQuotaGB,
                VoiceMinutes = plan.VoiceMinutes,
                SMSQuota = plan.SMSQuota,
                BillingType = plan.BillingType
            };
        }

        public static ServicePlan ToNewModel(this ServicePlanDto dto)
        {
            if (dto == null) return null!;

            return new ServicePlan
            {
                PlanName = dto.Name,
                Price = dto.Price,
                DataQuotaGB = dto.DataQuotaGB,
                VoiceMinutes = dto.VoiceMinutes,
                SMSQuota = dto.SMSQuota,
                BillingType = dto.BillingType,

                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
        }
        public static void UpdateExistingModel(this ServicePlanDto dto, ServicePlan existingPlan)
        {
            if (dto == null || existingPlan == null) return;

            existingPlan.PlanName = dto.Name;
            existingPlan.Price = dto.Price;
            existingPlan.DataQuotaGB = dto.DataQuotaGB;
            existingPlan.VoiceMinutes = dto.VoiceMinutes;
            existingPlan.SMSQuota = dto.SMSQuota;
            existingPlan.BillingType = dto.BillingType;
            existingPlan.UpdatedAt = DateTime.UtcNow;
        }
    }
}