using Microsoft.EntityFrameworkCore;
using MovieVerseMVC.Models;

namespace MovieVerseMVC.Data
{
    public class MovieDbContext : DbContext
    {
        public MovieDbContext(DbContextOptions<MovieDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}