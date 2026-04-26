using CanteenSystem.Data;
using CanteenSystem.Models;
using CanteenSystem.Reposatories.Interfaces;

namespace CanteenSystem.Reposatories.Implementation
{
    public class UserRepo : IUser
    {
        private readonly AppDbCotext _Context;
        public UserRepo(AppDbCotext Context)
        {
            _Context = Context;
        }
        public void Add(User Item)
        {
           _Context.Users.Add(Item);
            Save();
        }

        public void Delete(int id)
        {
            var item = _Context.Users.Find(id);
          
                _Context.Users.Remove(item);
                Save();
        }

        public List<User> GetAll()
        {
            return _Context.Users.ToList();
        }

        public User GetById(int id)
        {
            return _Context.Users.Find(id);
        }

        public void Save()
        {
           _Context.SaveChanges();
        }

        public void Update(User Item)
        {
            _Context.Users.Update(Item);
            Save();
        }
    }
}
