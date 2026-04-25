using Cinema.Models;
using Cinema.repo.irepo;
using Cinema.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class BookingController : Controller
    {
        private readonly iBookingrepo _brepo;
        private readonly iShowTimerepo _srepo;
        private readonly iUserrepo _urepo;

        public BookingController(iBookingrepo brepo,iShowTimerepo srepo,iUserrepo urepo)
        {
            _brepo=brepo;
            _srepo=srepo;
            _urepo = urepo;
        }
        // GET: BookingController
        public ActionResult Index()
        {
            var i = _brepo.getall();
            return View(i);
        }

        // GET: BookingController/Details/5
        public ActionResult Details(int id)
        {
            var m=_brepo.get(id);
            return View(m);
        }

        // GET: BookingController/Create
        public ActionResult Create()
        {
            var vm = new BookingVM()
            {
                showtimes=_srepo.getall(),
                users=_urepo.getall(),
            };
            return View(vm);
        }

        // POST: BookingController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BookingVM vm)
        {
            var i = new Booking()
            {
                NumberOfSeats = vm.NumberOfSeats,
                ShowTimeId = vm.ShowTimeId,
                BokkiingDate = vm.BokkiingDate,
                UserId = vm.UserId,

            };
            return View(i);
            return RedirectToAction("Index");
        }

        // GET: BookingController/Edit/5
        public ActionResult Edit(int id)
        {
            var vm=_brepo.get(id);
            var m = new BookingVM()
            {
                NumberOfSeats = vm.NumberOfSeats,
                ShowTimeId = vm.ShowTimeId,
                BokkiingDate = vm.BokkiingDate,
                UserId = vm.UserId,
                BookingId = vm.BookingId,
                users = _urepo.getall(),
                showtimes = _srepo.getall(),
            };

            return View(m);
        }

        // POST: BookingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BookingVM vm)
        {
            var m = new BookingVM()
            {
                NumberOfSeats = vm.NumberOfSeats,
                ShowTimeId = vm.ShowTimeId,
                BokkiingDate = vm.BokkiingDate,
                UserId = vm.UserId,
                BookingId = vm.BookingId,
               
            };
            return View(m);
            return RedirectToAction("Index");
        }

        //// GET: BookingController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: BookingController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int idn)
        {
           _brepo.delete(idn);
            return RedirectToAction("Index");
        }
    }
}
