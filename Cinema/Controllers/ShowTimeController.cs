using Cinema.Models;
using Cinema.repo.irepo;
using Cinema.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class ShowTimeController : Controller
    {
        private readonly iShowTimerepo _srepo;
        private readonly iHallrepo _hrepo;
        private readonly iMoviesrepo _mrepo;

        public ShowTimeController(iShowTimerepo srepo,iHallrepo hrepo,iMoviesrepo mrepo) 
        {
            _srepo=srepo;
            _hrepo=hrepo;
            _mrepo = mrepo;
        }
        // GET: ShowTimeController
        public ActionResult Index()
        {
            var m=_srepo.getall();
            return View(m);
        }

        // GET: ShowTimeController/Details/5
        public ActionResult Details(int id)
        {
            var  ak=_srepo.get(id);
            return View(ak);
        }

        // GET: ShowTimeController/Create
        public ActionResult Create()
        {
            var ak = new ShowTimeVM()
            {
                halls = _hrepo.getall(),
                movies = _mrepo.getall(),
            };
            return View(ak);
        }

        // POST: ShowTimeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ShowTimeVM vm)
        {
            var m = new ShowTime()
            {
                MovieId = vm.MovieId,
                HallId = vm.HallId,
                StartShow = vm.StartShow,

            };
            _srepo.add(m);
            return RedirectToAction("Index");
        }

        // GET: ShowTimeController/Edit/5
        public ActionResult Edit(int id)
        {
            var vm=_srepo.get(id);
            var ak = new ShowTimeVM()
            {
                movies=_mrepo.getall(),
                halls=_hrepo.getall(),
                HallId=vm.HallId,
                ShowTimeId=vm.ShowTimeId,
                StartShow=vm.StartShow,
                MovieId=vm.MovieId,

            };
            return View(ak);
        }

        // POST: ShowTimeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ShowTimeVM vm)
        {
            var ak = new ShowTime()
            {
                HallId = vm.HallId,
                ShowTimeId = vm.ShowTimeId,
                StartShow = vm.StartShow,
                MovieId = vm.MovieId,
            };
            _srepo.add(ak);
            return RedirectToAction("Index");
        }

        //// GET: ShowTimeController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: ShowTimeController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
          _srepo.delete(id);
            return RedirectToAction("Index");
        }
    }
}
