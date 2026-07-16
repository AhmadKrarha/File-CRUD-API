using CustomerCRUDproject.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerCRUDproject.DTOs
{
    public class SimCardDtos
    {
        public class SimCardRequestDto
        {
            public int? SubscriptionId { get; set; }

            [Required]
            [StringLength(20)]
            public string ICCID { get; set; } = string.Empty;

            [Required]
            [StringLength(15)]
            public string IMSI { get; set; } = string.Empty;

            [Required]
            [StringLength(15)]
            public string SIMType { get; set; } = "Physical";
        }
        public class SimCardResponseDto
        {
            public int Id { get; set; }

            public int? SubscriptionId { get; set; }

            public string ICCID { get; set; } = string.Empty;

            public string IMSI { get; set; } = string.Empty;

            public string SIMType { get; set; } = string.Empty;

            public DateTime CreatedAt { get; set; }

            public DateTime? UpdatedAt { get; set; }
        }

    }
}
