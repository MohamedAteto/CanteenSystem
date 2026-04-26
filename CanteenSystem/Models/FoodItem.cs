using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CanteenSystem.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemId { get; set; }
        [Required]
        public string? Name { get; set; }
        [Range(1,int.MaxValue)]
        public decimal Price { get; set; }
        [Required]
        public string? Category { get; set; }


        public int? CreatedByUserId { get; set; }
        [ForeignKey("CreatedByUserId")]
        public User? CreatedByUser { get; set; }

        public List<Order>? Orders { get; set; }
    }
}
