using System.ComponentModel.DataAnnotations;

namespace CustomerCRUDproject.Models
{
    public class Customer
    {
        [Required]
        public int Id { get; set; }
        
        [MinLength(2)]
        [MaxLength(50)]
        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [Required]
        public bool IsActive { get; set; } 
    }
}