using CanteenSystem.Models;
using CanteenSystem.Repos.Interface;
using Microsoft.IdentityModel.Tokens;

namespace CanteenSystem.Repos.Implementation
{
    public class UserRepo : IUserRepo
    {
        private readonly AppDbContext _context;
        public UserRepo(AppDbContext context)
        {
            _context = context;
        }

        public void Add(User item)
        {
            _context.Users.Add(item);
        }

        public void Delete(User item)
        {
            _context.Users.Remove(item);
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User GetById(int id)
        {
            return _context.Users.Find(id);
        }

        public void SaveCHanges()
        {
            _context.SaveChanges();
        }

        public void Update(User item)
        {
            _context.Users.Update(item);
        }
        public List<User> Search(string name)
        {
            var orders = _context.Users.AsQueryable();
            if(!name.IsNullOrEmpty())
                orders = orders.Where(o => o.UserName == name);
            return orders.ToList();

        }

        public List<User> SearchRole(string name)
        {
            return _context.Users.Where(u => u.Role == name).ToList();
        }
    }
}
