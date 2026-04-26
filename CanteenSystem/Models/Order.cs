using System.ComponentModel.DataAnnotations.Schema;

namespace CanteenSystem.Models
{
    public class Order
    {
            public int OrderId { get; set; }
            public DateTime OrderDate { get; set; } = DateTime.Now;
        public int TotalPrice { get; set; }
        public string Status { get; set; } = "Pending";



        public int StaffId { get; set; }
        [ForeignKey("StaffId")]
        public Staff? Staff { get; set; }


        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
      

        public int? FoodItemId { get; set; }
        [ForeignKey("FoodItemId")]
        public FoodItem? FoodItem { get; set; }

    }
}
