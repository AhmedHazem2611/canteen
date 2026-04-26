using System.ComponentModel.DataAnnotations;

namespace CanteenSystem.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; }
        [Required]
        [StringLength(11, MinimumLength =11)]
        public string PhoneNumber { get; set; }
        [Required]
        [StringLength(50, MinimumLength =8)]
        public string Password { get; set; }
        public string Role { get; set; }
        public List<Staff>? Staffs { get; set; } = new List<Staff>();
        public List<FoodItem>? FoodItems { get; set; } = new List<FoodItem>();
        public List<Order>? Orders { get; set; } = new List<Order>();


    }
}
