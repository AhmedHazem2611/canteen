using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CanteenSystem.Models
{
    public class FoodItem
    {
        [Key]
        public int FoddItemId { get; set; }
        [Required]
        public string FoodName { get; set; }
        public double Price { get; set; }
        [Required]
        public string Catagory { get; set; }
        public int? CreatedByUserId { get; set; }
        [ForeignKey("CreatedByUserId")]
        public User? User { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
