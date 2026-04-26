using CanteenSystem.Models;

namespace CanteenSystem.Repos.Interface
{
    public interface IUserRepo : IRepo<User>
    {
        public List<User> SearchRole(string name);
    }
}
