using CanteenSystem.Data;
using CanteenSystem.Models;
using CanteenSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CanteenSystem.Reposatories.Implementation
{
    public class FoodItemRepo : IFoodItem
    {
        private readonly AppDbCotext _Context;
        public FoodItemRepo(AppDbCotext Context)
        {
            _Context = Context;
        }
        public void Add(FoodItem Item)
        {
            _Context.FoodItems.Add(Item);
            Save();
        }

        public void Delete(int id)
        {
            var item = _Context.FoodItems.Find(id);

            _Context.FoodItems.Remove(item);
            Save();
        }

        public List<FoodItem> GetAll()
        {
            return _Context.FoodItems.Include(f => f.CreatedByUser).ToList();
        }

        public FoodItem GetById(int id)
        {
            return _Context.FoodItems.Include(f => f.CreatedByUser).FirstOrDefault(f => f.FoodItemId == id);
        }

        public void Save()
        {
            _Context.SaveChanges();
        }

        public void Update(FoodItem Item)
        {
            _Context.FoodItems.Update(Item);
            Save();
        }
    }
}
