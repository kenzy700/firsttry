using Cinema.Models;

namespace Cinema.ViewModel
{
    public class BookingVM
    {
        public int BookingId { get; set; }
        public DateOnly BokkiingDate { get; set; }
        public int NumberOfSeats { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public ShowTime ShowTime { get; set; }
        public int ShowTimeId { get; set; }
        public List<User> users { get; set; } = new List<User>();
        public List<ShowTime> showtimes{ get; set; }=new List<ShowTime>();

    }
}
