using CanteenSystem.Models;

namespace CanteenSystem.Reposatories.Interfaces
{
    public interface IFoodItem
    {
        public List<FoodItem> GetAll();
        public FoodItem GetById(int id);
        public void Add(FoodItem Item);
        public void Update(FoodItem Item);
        public void Delete(int id);
        public void Save();
    }
}
