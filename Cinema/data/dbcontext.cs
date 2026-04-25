using Cinema.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinema.data
{
    public class dbcontext:DbContext
    {
        public DbSet<User> users { get; set; }
        public DbSet<Hall> hall { get; set; }
        public DbSet<Movies> movies { get; set; }
        public DbSet<ShowTime> showTimes { get; set; }
        public DbSet<Booking> bookings { get; set; }

        public dbcontext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasMany(x=>x.Bookings).WithOne(a=>a.User).HasForeignKey(m=>m.UserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Movies>().HasMany(q => q.ShowTime).WithOne(v => v.Movie).HasForeignKey(i => i.MovieId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Hall>().HasMany(a => a.showTimes).WithOne(b => b.Hall).HasForeignKey(l => l.HallId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<ShowTime>().HasMany(a => a.bookings).WithOne(b => b.ShowTime).HasForeignKey(l => l.ShowTimeId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
