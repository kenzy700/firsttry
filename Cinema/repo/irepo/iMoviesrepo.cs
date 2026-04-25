using Cinema.Models;

namespace Cinema.repo.irepo
{
    public interface iMoviesrepo
    {
        void add(Movies u);
        Movies get(int id);
        List<Movies> getall();
        List<Movies> Search(string t);
        void delete(int id);
        void update(Movies u);
    }
}
