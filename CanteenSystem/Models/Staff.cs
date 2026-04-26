using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CanteenSystem.Models
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? JobTitle { get; set; }
        [StringLength(11)]
        public string? PhoneNumber { get; set; }
        public string? Status { get; set; } = "Available";


        public int? CreatedByUserId { get; set; }
        [ForeignKey("CreatedByUserId")]
        public User? CreatedByUser { get; set; }

    }
}
