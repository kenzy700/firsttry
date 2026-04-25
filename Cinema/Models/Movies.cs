using System.ComponentModel.DataAnnotations;

namespace Cinema.Models
{
    public class Movies
    {
        [Key]
        public int MoviesId { get; set; }
        public string Title { get; set; }
        public int Duration { get; set; }
        public string Genre { get; set; }
        public int RealeseYear { get; set; }
        public List<ShowTime> ShowTime { get; set; } = new List<ShowTime>();
    }
}
