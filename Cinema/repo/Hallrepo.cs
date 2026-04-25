using Cinema.data;
using Cinema.Models;
using Cinema.repo.irepo;

namespace Cinema.repo
{
    public class Hallrepo:iHallrepo
    {
        private readonly dbcontext _context;

        public Hallrepo(dbcontext context)
        {
            _context = context;
        }


        public void add(Hall u)
        {
            _context.hall.Add(u);
            _context.SaveChanges();
        }

        public void delete(int id)
        {
            var m = _context.hall.Find(id);
            _context.hall.Remove(m);
            _context.SaveChanges();
        }

        public Hall get(int id)
        {
            var a = _context.hall.Find(id);
            return a;
        }

        public List<Hall> getall()
        {
            return _context.hall.ToList();
        }

        public void update(Hall u)
        {
            _context.hall.Update(u);
            _context.SaveChanges();
        }
    }
}
