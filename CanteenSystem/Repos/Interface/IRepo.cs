using CanteenSystem.Models;

namespace CanteenSystem.Repos.Interface
{
    public interface IRepo<T>
    {
        public void Add(T item);
        public void Update(T item);
        public void Delete(T item);
        public List<T> GetAll();
        public T GetById(int id);
        public List<T> Search(string name);
        public void SaveCHanges();
    }
}