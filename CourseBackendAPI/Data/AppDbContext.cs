using CourseBackendAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseBackendAPI.Data
{
    public class AppDbContext :DbContext
    {
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Group> Groups { get; set; }    
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
