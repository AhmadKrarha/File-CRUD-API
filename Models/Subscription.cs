using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerCRUDproject.Models
{
    public class Subscription
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public Customer? Customer { get; set; }

        [Required]
        [StringLength(15)]
        public string MSISDN { get; set; } = string.Empty; // The actual phone number 

        [Required]
        public int PlanId { get; set; }

        [ForeignKey(nameof(PlanId))]
        public ServicePlan? ServicePlan { get; set; }

        [Required]
        public DateTime ActivationDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(20)]
        public string LineStatus { get; set; } = "Active"; // Active, Soft-Suspended, Terminated

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Required]
        public bool IsDeleted { get; set; } = false;

        // Navigation Property: One-to-One relationship with a SIM Card
        public SimCard? SimCard { get; set; }
    }
}