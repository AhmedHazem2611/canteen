using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CanteenSystem.Models
{
    public class StaffVM
    {
        public int StaffId { get; set; }
        public string StaffName { get; set; }
        public string JobTitle { get; set; }
        public string PhoneNumber { get; set; }
        public string Status { get; set; }
        public int CreatedByUserId { get; set; }
        public List<User>? Users { get; set; }
    }
}
