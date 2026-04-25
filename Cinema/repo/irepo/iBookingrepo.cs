using Cinema.Models;

namespace Cinema.repo.irepo
{
    public interface iBookingrepo
    {
        void add(Booking u);
        Booking get(int id);
        List<Booking> getall();
        void delete(int id);
        void update(Booking u);
    }
}
