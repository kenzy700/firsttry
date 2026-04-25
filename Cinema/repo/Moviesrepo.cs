using Cinema.data;
using Cinema.Models;
using Cinema.repo.irepo;

namespace Cinema.repo
{
    public class Moviesrepo:iMoviesrepo
    {
        private readonly dbcontext _context;

        public Moviesrepo(dbcontext context)
        {
            _context = context;
        }
        public List<Movies> Search(string t)
        {
            var m=_context.movies.Where(x=>x.Title.Contains(t)).ToList();
            return m;
        }

     public  void add(Movies u)
        {
            _context.movies.Add(u);
            _context.SaveChanges();
        }

       public void delete(int id)
        {
            var m = _context.movies.Find(id);
            _context.movies.Remove(m);
            _context.SaveChanges();
        }

      public  Movies get(int id)
        {
            var a = _context.movies.Find(id);
            return a;
        }

      public  List<Movies> getall()
        {
            return _context.movies.ToList();
        }

        public void update(Movies u)
        {
            _context.movies.Update(u);
            _context.SaveChanges();
        }
    }
}
