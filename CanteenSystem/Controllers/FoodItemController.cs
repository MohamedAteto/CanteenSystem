using CanteenSystem.Models;
using CanteenSystem.Reposatories.Interfaces;
using CanteenSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CanteenSystem.Controllers
{
    public class FoodItemController : Controller
    {
        private readonly IFoodItem frepo;
        private readonly IUser urepo;
        public FoodItemController(IFoodItem frepo, IUser urepo)
        {
            this.frepo = frepo;
            this.urepo = urepo;
        }
        // GET: UserController
        public ActionResult Index()
        {
            var data = frepo.GetAll().Select(s => new FoodItemVM
            {
                FoodItemId = s.FoodItemId,
                UserName = s.CreatedByUser?.Username,
                Name = s.Name,
                Category = s.Category,
                Price = s.Price,
                UserId = s.CreatedByUserId,
            }).ToList();
            return View(data);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var item = frepo.GetById(id);

            if (item == null)
                return NotFound();

            
            return View(item);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            var vm = new FoodItemVM
            {
                users = urepo.GetAll().Where(o => o.Role == "Admin").Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Username,
                }).ToList()
            };
            return View(vm);
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FoodItemVM vm)
        {
            frepo.Add(new FoodItem
            {
                CreatedByUserId = vm.UserId,
                Category = vm.Category,
                Price = vm.Price,
                Name = vm.Name,

            });
            return RedirectToAction("Index");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = frepo.GetById(id);
            var vm = new FoodItemVM
            {
                FoodItemId = s.FoodItemId,
                users = urepo.GetAll().Where(o => o.Role == "Admin").Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Username,
                }).ToList()
            };
            return View(vm);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit( FoodItemVM vm)
        {
            var foodItem = frepo.GetById(vm.FoodItemId);
            if (foodItem == null)
                return NotFound();
        
            foodItem.CreatedByUserId = vm.UserId;
            foodItem.Category = vm.Category;
            foodItem.Price = vm.Price;
            foodItem.Name = vm.Name;
            frepo.Update(foodItem);
            return RedirectToAction("Index");
         }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var s = frepo.GetById(id);
            if (s == null)
                return NotFound();

            return View(s);
        }

        // POST: UserController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDelete(int id)
        {
            frepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
