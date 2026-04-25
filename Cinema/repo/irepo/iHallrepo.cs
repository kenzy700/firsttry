using Cinema.Models;

namespace Cinema.repo.irepo
{
    public interface iHallrepo
    {
        void add(Hall u);
        Hall get(int id);
        List<Hall> getall();
        void delete(int id);
        void update(Hall u);
    }
}
