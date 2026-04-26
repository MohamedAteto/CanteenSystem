using CanteenSystem.Models;
using CanteenSystem.Reposatories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CanteenSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly IUser repo;
        public UserController(IUser repo)
        {
            this.repo = repo;
        }







        public IActionResult Index(string Role)
        {
            var item = repo.GetAll();
            if(!string.IsNullOrEmpty(Role))
            {
                item = item.Where(s => s.Role.Contains(Role)).ToList();
            }
            return View(item);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            repo.Add(user);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = repo.GetById(id);
            if (item == null)
                return NotFound();
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            repo.Update(user);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var item = repo.GetById(id);
            if (item == null)
                return NotFound();
            return View(item);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int id)
        {
            var item = repo.GetById(id);
            if (item == null)
                return NotFound();

            repo.Delete(id);
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var item = repo.GetById(id);
            if (item == null)
                return NotFound();
            return View(item);
        }

    }
}
