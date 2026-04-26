using System.ComponentModel.DataAnnotations;

namespace CanteenSystem.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string? Username { get; set; }
        [MaxLength(8), Required]
        public string? Password { get; set; }
        public string? Role { get; set; }
        [EmailAddress, Required]
        public string? Email { get; set; }
        [StringLength(11)]
        public string? PhoneNumber { get; set; }



        public List<Staff>? Staffs { get; set; }
        public List<FoodItem>? FoodItems { get; set; }
        public List<Order>? Orders { get; set; }
    }
}
