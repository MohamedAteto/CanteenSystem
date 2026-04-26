using CanteenSystem.Models;

namespace CanteenSystem.Reposatories.Interfaces
{
    public interface IUser
    {
        public List<User> GetAll();
        public User GetById(int id);
        public void Add(User Item);
        public void Update(User Item);
        public void Delete(int id);
        public void Save();


    }
}
