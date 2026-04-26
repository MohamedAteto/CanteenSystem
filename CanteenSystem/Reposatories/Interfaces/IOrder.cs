using CanteenSystem.Models;

namespace CanteenSystem.Reposatories.Interfaces
{
    public interface IOrder
    {
        public List<Order> GetAll();
        public Order GetById(int id);
        public void Add(Order Item);
        public void Update(Order Item);
        public void Delete(int id);
        public void Save();
    }
}
