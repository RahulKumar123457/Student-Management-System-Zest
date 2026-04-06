using Microsoft.EntityFrameworkCore;
using Student_Management_System_ZEST.Models;

namespace Student_Management_System_ZEST.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}