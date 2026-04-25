using Cinema.Models;

namespace Cinema.ViewModel
{
    public class ShowTimeVM
    {
        public int ShowTimeId { get; set; }
        public DateOnly StartShow { get; set; }
        public int MovieId { get; set; }
        public Movies Movie { get; set; }
        public int HallId { get; set; }
        public Hall Hall { get; set; }
        public List<Hall> halls { get; set; } = new List<Hall>();
        public List<Movies>movies { get; set; }=new List<Movies>();
    }
}

    