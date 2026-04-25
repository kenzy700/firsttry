using Cinema.Models;

namespace Cinema.repo.irepo
{
    public interface iShowTimerepo
    {
        void add(ShowTime u);
        ShowTime get(int id);
        List<ShowTime> getall();
        void delete(int id);
        void update(ShowTime u);
    }
}
