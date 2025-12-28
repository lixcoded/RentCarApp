using Microsoft.EntityFrameworkCore;
using RentCarApp.Models;

namespace RentCarApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<MsCustomer> MsCustomer { get; set; }
        public DbSet<MsCar> MsCar { get; set; }
        public DbSet<MsCarImages> MsCarImages { get; set; } 
        public DbSet<TrRental> TrRental { get; set; }
        public DbSet<TrPayment> TrPayment { get; set; }
        public DbSet<MsEmployee> MsEmployee { get; set; }
        public DbSet<TrMaintenance> TrMaintenance { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<MsCar>().ToTable("MsCar");
            modelBuilder.Entity<MsCustomer>().ToTable("MsCustomer");
            modelBuilder.Entity<TrRental>().ToTable("TrRental");
            modelBuilder.Entity<TrPayment>().ToTable("TrPayment");
            modelBuilder.Entity<MsEmployee>().ToTable("MsEmployee");
            modelBuilder.Entity<TrMaintenance>().ToTable("TrMaintenance");
            modelBuilder.Entity<MsCarImages>().ToTable("MsCarImages");


            modelBuilder.Entity<MsCarImages>().ToTable("MsCarImages")
                .HasOne(ci => ci.Car) 
                .WithMany(c => c.MsCarImages) 
                .HasForeignKey(ci => ci.Car_id); 
        }
    }
}