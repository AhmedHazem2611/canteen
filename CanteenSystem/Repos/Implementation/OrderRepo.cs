using CanteenSystem.Models;
using CanteenSystem.Repos.Interface;

namespace CanteenSystem.Repos.Implementation
{
    public class OrderRepo : IRepo<Order>
    {
        private readonly AppDbContext _context;
        public OrderRepo(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Order item)
        {
            _context.Orders.Add(item);
        }

        public void Delete(Order item)
        {
            _context.Orders.Remove(item);
        }

        public List<Order> GetAll()
        {
            return _context.Orders.ToList();
        }

        public Order GetById(int id)
        {
            return _context.Orders.Find(id);
        }

        public void SaveCHanges()
        {
            _context.SaveChanges();
        }

        public List<Order> Search(string name)
        {
            throw new NotImplementedException();
        }

        public void Update(Order item)
        {
            _context.Orders.Update(item);
        }
    }
}
