using CanteenSystem.Models;
using CanteenSystem.Reposatories.Interfaces;
using CanteenSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CanteenSystem.Controllers
{
    public class StaffController : Controller
    {
        private readonly IStaff repo;
        private readonly IUser urepo;
        public StaffController(IStaff repo, IUser urepo)
        {
            this.repo = repo;
            this.urepo = urepo;
        }

        public IActionResult Index(string Name)
        {
            var staffList = repo.GetAll() ?? new List<Staff>();
            if (!string.IsNullOrEmpty(Name))
            {
                staffList = staffList.Where(s => s.Name.Contains(Name)).ToList();
            }
            return View(staffList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var item = new StaffVM
            {
                Users = urepo.GetAll().Where(s => s.Role == "Admin").Select(s => new SelectListItem
                {
                    Value = s.UserId.ToString(),
                    Text = s.Username
                }).ToList()
            };

            return View(item);
        }
        [HttpPost]
        public IActionResult Create(StaffVM staffVM)
        {
            if (!ModelState.IsValid)
            {
                staffVM.Users = urepo.GetAll().Select(s => new SelectListItem
                {
                    Value = s.UserId.ToString(),
                    Text = s.Username
                }).ToList();
                return View(staffVM);
            }
            var staff = new Staff
            {
                Name = staffVM.Name,
                JobTitle = staffVM.JobTitle,
                PhoneNumber = staffVM.PhoneNumber,
                Status = staffVM.Status,
                CreatedByUserId = staffVM.CreatedByUserId
            };
            repo.Add(staff);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = repo.GetById(id);
            if (item == null)
                return NotFound();
            var staffVM = new StaffVM
            {
                StaffId = item.StaffId,
                Name = item.Name,
                JobTitle = item.JobTitle,
                PhoneNumber = item.PhoneNumber,
                Status = item.Status,
                CreatedByUserId = item.CreatedByUserId,

                Users = urepo.GetAll().Where(s => s.Role == "Admin").Select(s => new SelectListItem
                {
                    Value = s.UserId.ToString(),
                    Text = s.Username
                }).ToList()
            };
            return View(staffVM);
        }
        [HttpPost]
        public IActionResult Edit(StaffVM staffVM)
        {
            if (!ModelState.IsValid)
            {
                staffVM.Users = urepo.GetAll().Select(s => new SelectListItem
                {
                    Value = s.UserId.ToString(),
                    Text = s.Username
                }).ToList();
                return View(staffVM);
            }
            var staff = new Staff
            {
                StaffId = staffVM.StaffId,
                Name = staffVM.Name,
                JobTitle = staffVM.JobTitle,
                PhoneNumber = staffVM.PhoneNumber,
                Status = staffVM.Status,
                CreatedByUserId = staffVM.CreatedByUserId
            };
            repo.Update(staff);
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
        [HttpPost,ActionName("Delete")]
        public IActionResult ConirmDelete(int id)
        {
            var item = repo.GetById(id);
            if(item == null)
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