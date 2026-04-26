using CanteenSystem.Models;
using CanteenSystem.Repos.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CanteenSystem.Controllers
{
    public class StaffController : Controller
    {
        private readonly IRepo<Staff> StaffRepo;
        private readonly IUserRepo UserRepo;
        public StaffController(IRepo<Staff> staffRepo, IUserRepo userRepo)
        {
            StaffRepo = staffRepo;
            UserRepo = userRepo;
        }

        public ActionResult Index()
        {
            return View(StaffRepo.GetAll());
        }

        // GET: StaffController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: StaffController/Create
        public ActionResult Create()
        {
            StaffVM vm = new StaffVM { Users = UserRepo.SearchRole("Admin") };
            return View(vm);
        }

        // POST: StaffController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(StaffVM vM)
        {
            if (ModelState.IsValid)
            {
               Staff staff = new Staff
               {
                   StaffName = vM.StaffName,
                   JobTitle = vM.JobTitle,
                   PhoneNumber = vM.PhoneNumber,
                   Status = vM.Status,
                   CreatedByUserId = vM.CreatedByUserId
               };

               StaffRepo.Add(staff);
               StaffRepo.SaveCHanges();
                return RedirectToAction(nameof(Index));
            }
            vM.Users = UserRepo.SearchRole("Admin");
            return View(vM);
        }

        // GET: StaffController/Edit/5
        public ActionResult Edit(int id)
        {
            Staff staff = StaffRepo.GetById(id);
            StaffVM staffVM = new StaffVM
            {
                StaffId = staff.StaffId,
                StaffName = staff.StaffName,
                JobTitle = staff.JobTitle,
                PhoneNumber = staff.PhoneNumber,
                Status = staff.Status,
                CreatedByUserId = staff.CreatedByUserId.Value,
                Users = UserRepo.SearchRole("Admin")
            };

            return View(staffVM);
        }

        // POST: StaffController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(StaffVM vM)
        {
            if (ModelState.IsValid)
            {
               Staff staff = new Staff
               {
                   StaffId =vM.StaffId,
                   StaffName = vM.StaffName,
                   JobTitle = vM.JobTitle,
                   PhoneNumber = vM.PhoneNumber,
                   Status = vM.Status,
                   CreatedByUserId = vM.CreatedByUserId
               };

               StaffRepo.Update(staff);
               StaffRepo.SaveCHanges();
                return RedirectToAction(nameof(Index));
            }
            vM.Users = UserRepo.SearchRole("Admin");
            return View(vM);
        }

        // GET: StaffController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: StaffController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
