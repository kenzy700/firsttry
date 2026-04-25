using System;

namespace Cinema.Models
{
    public class ShowTime
    {
        public int ShowTimeId { get; set; }
        public DateOnly StartShow { get; set; }
        public int MovieId { get; set; }
        public Movies Movie { get; set; }
        public int HallId { get; set; }
        public Hall Hall { get; set; }
        public List<Booking> bookings { get; set; } = new List<Booking>();
    }
}
