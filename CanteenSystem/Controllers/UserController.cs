using CanteenSystem.Models;
using CanteenSystem.Repos.Implementation;
using CanteenSystem.Repos.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace CanteenSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly IRepo<User> userRepo;
        public UserController(IRepo<User> userRepo)
        {
            this.userRepo = userRepo;
        }

        public ActionResult Index()
        {
            return View(userRepo.GetAll());
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                userRepo.Add(user);
                userRepo.SaveCHanges();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(userRepo.GetById(id));
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                userRepo.Update(user);
                userRepo.SaveCHanges();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var user = userRepo.GetById(id);
            if (user != null)
            {
                return View(userRepo.GetById(id));
            }
            else
                return NotFound();
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(User user)
        {
            userRepo.Delete(user);
            userRepo.SaveCHanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public ActionResult Search(string Name)
        {
            return View("Index", userRepo.Search(Name));
        }
    }
}
