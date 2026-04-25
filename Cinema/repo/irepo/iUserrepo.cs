using Cinema.Models;

namespace Cinema.repo.irepo
{
    public interface iUserrepo
    {
        void add(User u);
        User get(int id);
        List<User> getall();
        void delete(int id);
        void update(User u);
    }
}
