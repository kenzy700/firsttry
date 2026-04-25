using Cinema.Models;
using Cinema.repo.irepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class UserController : Controller
    {
        private readonly iUserrepo _repo;

        public UserController(iUserrepo repo) 
        {
            _repo = repo;
        }   
        // GET: User
        public ActionResult Index()
        {
            var m = _repo.getall();
            return View(m);
        }

        // GET: User/Details/5
        public ActionResult Details(int id)
        {
            var i=_repo.get(id);
            return View(i);
        }

        // GET: User/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: User/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User u)
        {

            _repo.add(u);
            return RedirectToAction("Index");
        }

        // GET: User/Edit/5
        public ActionResult Edit(int id)
        {
            var m= _repo.get(id);
            return View(m);
        }

        // POST: User/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User u)
        {
            _repo.update(u);
            return RedirectToAction("Index");
        }

        //// GET: User/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: User/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
           _repo.delete(id);
            return RedirectToAction("Index");
        }
    }
}
