using CanteenSystem.Models;
using CanteenSystem.Repos.Interface;

namespace CanteenSystem.Repos.Implementation
{
    public class FoodItemRepo : IRepo<FoodItem>
    {
        private readonly AppDbContext _context;
        public FoodItemRepo(AppDbContext context)
        {
            _context = context;
        }

        public void Add(FoodItem item)
        {
            _context.FoodItems.Add(item);
        }

        public void Delete(FoodItem item)
        {
            _context.FoodItems.Remove(item);
        }

        public List<FoodItem> GetAll()
        {
            return _context.FoodItems.ToList(); 
        }

        public FoodItem GetById(int id)
        {
            return _context.FoodItems.Find(id);
        }

        public void SaveCHanges()
        {
            _context.SaveChanges();
        }

        public List<FoodItem> Search(string name)
        {
            throw new NotImplementedException();
        }

        public void Update(FoodItem item)
        {
            _context.FoodItems.Update(item);
        }
    }
}
