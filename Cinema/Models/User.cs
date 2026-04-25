using System.ComponentModel.DataAnnotations;

namespace Cinema.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; }

        public string Phone { get; set; }
        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
