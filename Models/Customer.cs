using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CustomerCRUDproject.Models
{
    public class Customer
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Phone]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string CustomerSegment { get; set; } = "Consumer"; 

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active"; 

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Required]
        public bool IsDeleted { get; set; } = false;

        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}