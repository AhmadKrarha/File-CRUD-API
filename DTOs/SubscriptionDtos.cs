using System.ComponentModel.DataAnnotations;

namespace CustomerCRUDproject.DTOs
{
    public class SubscriptionDtos
    {
        public class SubscriptionResponseDto
        {
            public int Id { get; set; }

            public int CustomerId { get; set; }

            public string MSISDN { get; set; } = string.Empty;

            public int PlanId { get; set; }

            public DateTime ActivationDate { get; set; }

            public string LineStatus { get; set; } = string.Empty;

            public DateTime CreatedAt { get; set; }

            public DateTime? UpdatedAt { get; set; }
        }
        public class SubscriptionRequestDto
        {
            [Required]
            public int CustomerId { get; set; }

            [Required]
            [StringLength(15)]
            public string MSISDN { get; set; } = string.Empty;

            [Required]
            public int PlanId { get; set; }

            [Required]
            public DateTime ActivationDate { get; set; }

            [Required]
            [StringLength(20)]
            public string LineStatus { get; set; } = "Active";
        }
    }
}
