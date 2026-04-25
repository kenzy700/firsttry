using Cinema.data;
using Cinema.Models;
using Cinema.repo.irepo;
using Microsoft.EntityFrameworkCore;

namespace Cinema.repo
{
    public class Bookingrepo:iBookingrepo
    {
        private readonly dbcontext _context;

        public Bookingrepo(dbcontext context)
        {
            _context = context;
        }
      

        public void add(Booking u)
        {
            _context.bookings.Add(u);
            _context.SaveChanges();
        }

        public void delete(int id)
        {
            var m = _context.bookings.Find(id);
            _context.bookings.Remove(m);
            _context.SaveChanges();
        }

        public Booking get(int id)
        {
            var a = _context.bookings.Include(m => m.User).Include(q => q.ShowTime).FirstOrDefault(n=>n.BookingId==id);
            return a;
        }

        public List<Booking> getall()
        {
            return _context.bookings.Include(m=>m.User).Include(q=>q.ShowTime).ToList();
        }

        public void update(Booking u)
        {
            _context.bookings.Update(u);
            _context.SaveChanges();
        }
    }
}
