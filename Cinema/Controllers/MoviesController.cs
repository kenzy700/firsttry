using Cinema.Models;
using Cinema.repo.irepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class MoviesController : Controller
    {
        private readonly iMoviesrepo _repo;

        public MoviesController(iMoviesrepo repo)
        {
            _repo=repo;
        }
        // GET: MoviesController
        public ActionResult Index(string? name)
        {
            var m = _repo.getall();
            if (!string.IsNullOrEmpty(name))
            {
                m=_repo.Search(name);
            }
            return View(m);
        }

        // GET: MoviesController/Details/5
        public ActionResult Details(int id)
        {
            var b=_repo.get(id);
            return View(b);
        }

        // GET: MoviesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MoviesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Movies m)
        {
            _repo.add(m);
            return RedirectToAction("Index");
        }

        // GET: MoviesController/Edit/5
        public ActionResult Edit(int id)
        {
            var m = _repo.get(id);
            return View(m);
        }

        // POST: MoviesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Movies m)
        {
         _repo.update(m);
            return RedirectToAction("Index");
        }

        //// GET: MoviesController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: MoviesController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
          _repo.delete(id);
            return RedirectToAction("Index");
        }
    }
}
