using CanteenSystem.Data;
using CanteenSystem.Models;
using CanteenSystem.Reposatories.Interfaces;

namespace CanteenSystem.Reposatories.Implementation
{
    public class OrderRepo : IOrder
    {
        private readonly AppDbCotext _Context;
        public OrderRepo(AppDbCotext Context)
        {
            _Context = Context;
        }
        public void Add(Order Item)
        {
            _Context.Orders.Add(Item);
            Save();
        }

        public void Delete(int id)
        {
            var item = _Context.Orders.Find(id);

            _Context.Orders.Remove(item);
            Save();
        }

        public List<Order> GetAll()
        {
            return _Context.Orders.ToList();
        }

        public Order GetById(int id)
        {
            return _Context.Orders.Find(id);
        }

        public void Save()
        {
            _Context.SaveChanges();
        }

        public void Update(Order Item)
        {
            _Context.Orders.Update(Item);
            Save();
        }
    }
}
