using Cinema.data;
using Cinema.Models;
using Cinema.repo.irepo;

namespace Cinema.repo
{
    public class Userrepo:iUserrepo
    {
        private readonly dbcontext _context;

        public Userrepo(dbcontext context)
        {
         _context=context;
        }

      public  void add(User u)
        {
            _context.users.Add(u);
            _context.SaveChanges();
        }

       public void delete(int id)
        {
            var m = _context.users.Find(id);
            _context.users.Remove(m);
            _context.SaveChanges();
        }

      public  User get(int id)
        {
            var a = _context.users.Find(id);
            return a;
        }

       public List<User> getall()
        {
            return _context.users.ToList();
        }

       public void update(User u)
        {
            _context.users.Update(u);
            _context.SaveChanges();
        }
    }
}
