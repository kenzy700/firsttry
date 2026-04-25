using Cinema.Models;
using Cinema.repo.irepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class HallController : Controller
    {
        private readonly iHallrepo _repo;

        public HallController(iHallrepo repo)
        {
            _repo = repo;
        }
        // GET: Hallrepo
        public ActionResult Index()
        {
            var ak=_repo.getall();
            return View(ak);
        }

        // GET: Hallrepo/Details/5
        public ActionResult Details(int id)
        {
            var i=_repo.get(id);
            return View(i);
        }

        // GET: Hallrepo/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Hallrepo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Hall h)
        {
           _repo.add(h);
            return RedirectToAction("Index");
        }

        // GET: Hallrepo/Edit/5
        public ActionResult Edit(int id)
        {
            var n=_repo.get(id);
            return View(n);
        }

        // POST: Hallrepo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Hall h)
        {
            _repo.update(h);
            return RedirectToAction("Index");
        }

        //// GET: Hallrepo/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: Hallrepo/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
           _repo.delete(id);
            return RedirectToAction("Index");
        }
    }
}
