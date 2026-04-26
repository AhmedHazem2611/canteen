using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CanteenSystem.Models
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }
        [Required]
        public string StaffName { get; set; }
        [Required]
        public string JobTitle { get; set; }
        [Required]
        [StringLength(11, MinimumLength = 11)]
        public string PhoneNumber { get; set; }
        public string Status { get; set; }
        public int? CreatedByUserId { get; set; }
        [ForeignKey("CreatedByUserId")]
        public User? User { get; set; }
        public List<Order>? Orders { get; set; } = new List<Order>();
    }
}
