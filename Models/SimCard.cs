using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerCRUDproject.Models
{
    public class SimCard
    {
        [Key]
        public int Id { get; set; }
        public int? SubscriptionId { get; set; }

        [ForeignKey(nameof(SubscriptionId))]
        public Subscription? Subscription { get; set; }

        [Required]
        [StringLength(20)]
        public string ICCID { get; set; } = string.Empty; // Unique 19-20 digit SIM serial number

        [Required]
        [StringLength(15)]
        public string IMSI { get; set; } = string.Empty; // International Mobile Subscriber Identity

        [Required]
        [StringLength(15)]
        public string SIMType { get; set; } = "Physical"; // Physical or eSIM

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Required]
        public bool IsDeleted { get; set; } = false;
    }
}