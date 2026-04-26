using CanteenSystem.Models;

namespace CanteenSystem.Reposatories.Interfaces
{
    public interface IStaff
    {
        public List<Staff> GetAll();
        public Staff GetById(int id);
        public void Add(Staff Item);
        public void Update(Staff Item);
        public void Delete(int id);
        public void Save();
    }
}
