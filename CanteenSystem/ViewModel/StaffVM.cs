using CanteenSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CanteenSystem.ViewModel
{
    public class StaffVM
    {
        public int StaffId { get; set; }
        public string?Name { get; set; }
        public string? JobTitle { get; set; }

        public string? PhoneNumber { get; set; }
        public string? Status { get; set; }
        public int? CreatedByUserId { get; set; }

        public List<SelectListItem>? Users { get; set; }
    }
}
