using Microsoft.EntityFrameworkCore;

namespace WD_HK_TrackingSystem.Models
{
    public class Dbcontext : DbContext 
    {
        public Dbcontext(DbContextOptions<Dbcontext> options)
        : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<Locker> Lockers { get; set; }
        public DbSet<Check> Checks { get; set; }
    }
}
