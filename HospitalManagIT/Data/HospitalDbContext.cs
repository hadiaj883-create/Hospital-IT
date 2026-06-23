using HospitalManagIT.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagIT.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(
        DbContextOptions<HospitalDbContext> options)
        : base(options)
        {
        }

    public DbSet<Computer> Computers { get; set; }

        public DbSet<Printer> Printers { get; set; }

        public DbSet<Software> Softwares { get; set; }

        public DbSet<MonitorInfo> Monitors { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Alert> Alerts { get; set; }
        public DbSet<Maintenance> Maintenances { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Computer>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }

}
