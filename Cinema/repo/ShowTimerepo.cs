using Cinema.data;
using Cinema.Models;
using Cinema.repo.irepo;
using Microsoft.EntityFrameworkCore;

namespace Cinema.repo
{
    public class ShowTimerepo:iShowTimerepo
    {
        private readonly dbcontext _context;

        public ShowTimerepo(dbcontext context)
        {
            _context = context;
        }


        public void add(ShowTime u)
        {
            _context.showTimes.Add(u);
            _context.SaveChanges();
        }

        public void delete(int id)
        {
            var m = _context.showTimes.Find(id);
            _context.showTimes.Remove(m);
            _context.SaveChanges();
        }

        public ShowTime get(int id)
        {
            var a = _context.showTimes.Include(z => z.Hall).Include(m => m.Movie).FirstOrDefault(m => m.ShowTimeId == id);
            return a;
        }

        public List<ShowTime> getall()
        {
            return _context.showTimes.Include(z=>z.Hall).Include(m=>m.Movie).ToList();
        }

        public void update(ShowTime u)
        {
            _context.showTimes.Update(u);
            _context.SaveChanges();
        }
    }
}
