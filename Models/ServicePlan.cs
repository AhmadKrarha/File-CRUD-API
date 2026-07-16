using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerCRUDproject.Models
{
    public class ServicePlan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string PlanName { get; set; } = string.Empty;

        [Required]
        public int DataQuotaGB { get; set; }

        [Required]
        public int VoiceMinutes { get; set; }

        [Required]
        public int SMSQuota { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [StringLength(20)]
        public string BillingType { get; set; } = "Postpaid"; // Prepaid or Postpaid

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Required]
        public bool IsDeleted { get; set; } = false;

        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}