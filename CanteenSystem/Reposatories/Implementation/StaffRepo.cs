using CanteenSystem.Data;
using CanteenSystem.Models;
using CanteenSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CanteenSystem.Reposatories.Implementation
{
    public class StaffRepo : IStaff
    {
        private readonly AppDbCotext _Context;
        public StaffRepo(AppDbCotext Context)
        {
            _Context = Context;
        }
        public void Add(Staff Item)
        {
            _Context.Staffs.Add(Item);
            Save();
        }

        public void Delete(int id)
        {
            var item = _Context.Staffs.Find(id);

            _Context.Staffs.Remove(item);
            Save();
        }

        public List<Staff> GetAll()
        {
            return _Context.Staffs
                .Include(s => s.CreatedByUser)
                .ToList();
        }

        public Staff GetById(int id)
        {
            return _Context.Staffs
                .Include(s => s.CreatedByUser)
                .FirstOrDefault(s => s.StaffId == id);
        }

        public void Save()
        {
            _Context.SaveChanges();
        }

        public void Update(Staff Item)
        {
            _Context.Staffs.Update(Item);
            Save();
        }
    }
}
