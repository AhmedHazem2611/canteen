using CanteenSystem.Models;
using CanteenSystem.Repos.Interface;
using Microsoft.IdentityModel.Tokens;

namespace CanteenSystem.Repos.Implementation
{
    public class StaffRepo : IRepo<Staff>
    {
        private readonly AppDbContext _context;
        public StaffRepo(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Staff item)
        {
            _context.Staffs.Add(item);
        }

        public void Delete(Staff item)
        {
            _context.Staffs.Remove(item);
        }

        public List<Staff> GetAll()
        {
            return _context.Staffs.ToList(); 
        }

        public Staff GetById(int id)
        {
            return _context.Staffs.Find(id);
        }

        public void SaveCHanges()
        {
            _context.SaveChanges();
        }

        public List<Staff> Search(string name)
        {
            var StaffList = _context.Staffs.AsQueryable();
            if (!name.IsNullOrEmpty())
                StaffList = StaffList.Where(o => o.StaffName == name);
            return StaffList.ToList();
        }

        public void Update(Staff item)
        {
            _context.Staffs.Update(item);
        }
    }
}
