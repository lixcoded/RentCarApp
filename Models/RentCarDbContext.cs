using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
namespace RentCarApp.Models;

public partial class RentCarDbContext : DbContext
{
    public RentCarDbContext()
    {
    }

    public RentCarDbContext(DbContextOptions<RentCarDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MsCar> MsCars { get; set; }

    public virtual DbSet<MsCarImages> MsCarImages { get; set; }

    public virtual DbSet<MsCustomer> MsCustomers { get; set; }

    public virtual DbSet<MsEmployee> MsEmployees { get; set; }

    public virtual DbSet<TrMaintenance> TrMaintenances { get; set; }

    public virtual DbSet<TrPayment> TrPayments { get; set; }

    public virtual DbSet<TrRental> TrRentals { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=WIN-DNLULN6KDPP;Database=RentCarDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MsCar>(entity =>
        {
            entity.HasKey(e => e.Car_id).HasName("PK__MsCar__52395FD139B34F08");

            entity.ToTable("MsCar");

            entity.Property(e => e.Car_id)
                .HasMaxLength(36)
                .HasColumnName("Car_id");
            entity.Property(e => e.license_Plate)
                .HasMaxLength(50)
                .HasColumnName("license_plate");
            entity.Property(e => e.model)
                .HasMaxLength(100)
                .HasColumnName("model");
            entity.Property(e => e.name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.number_of_car_seats).HasColumnName("number_of_car_seats");
            entity.Property(e => e.price_per_day)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price_per_day");
            entity.Property(e => e.status).HasColumnName("status");
            entity.Property(e => e.transmission)
                .HasMaxLength(100)
                .HasColumnName("transmission");
            entity.Property(e => e.year).HasColumnName("year");
        });

        modelBuilder.Entity<MsCarImages>(entity =>
        {
            entity.HasKey(e => e.Image_car_id).HasName("PK__MsCarIma__ADBC962739CD660E");

            entity.Property(e => e.Image_car_id)
                .HasMaxLength(36)
                .HasColumnName("Image_car_id");
            entity.Property(e => e.Car_id)
                .HasMaxLength(36)
                .HasColumnName("Car_id");
            entity.Property(e => e.image_link)
                .HasMaxLength(200)
                .HasColumnName("image_link");

            entity.HasOne(d => d.Car).WithMany(p => p.MsCarImages)
                .HasForeignKey(d => d.Car_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CarImages_Car");
        });

        modelBuilder.Entity<MsCustomer>(entity =>
        {
            entity.HasKey(e => e.Customer_id).HasName("PK__MsCustom__8CB382B1DD2B1100");

            entity.ToTable("MsCustomer");

            entity.Property(e => e.Customer_id)
                .HasMaxLength(36)
                .HasColumnName("Customer_id");
            entity.Property(e => e.address)
                .HasMaxLength(500)
                .HasColumnName("address");
            entity.Property(e => e.driver_license_number)
                .HasMaxLength(100)
                .HasColumnName("driver_license_number");
            entity.Property(e => e.email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.password)
                .HasMaxLength(100)
                .HasColumnName("password");
            entity.Property(e => e.phone_number)
                .HasMaxLength(50)
                .HasColumnName("phone_number");
        });

        modelBuilder.Entity<MsEmployee>(entity =>
        {
            entity.HasKey(e => e.Employee_id).HasName("PK__MsEmploy__781228D9A17D592D");

            entity.ToTable("MsEmployee");

            entity.Property(e => e.Employee_id)
                .HasMaxLength(36)
                .HasColumnName("Employee_id");
            entity.Property(e => e.email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.phone_number)
                .HasMaxLength(50)
                .HasColumnName("phone_number");
            entity.Property(e => e.position)
                .HasMaxLength(100)
                .HasColumnName("position");
        });

        modelBuilder.Entity<TrMaintenance>(entity =>
        {
            entity.HasKey(e => e.Maintenance_id).HasName("PK__TrMainte__CCA51FA74442D42B");

            entity.ToTable("TrMaintenance");

            entity.Property("e.Maintenance_id")
                .HasMaxLength(36)
                .HasColumnName("Maintenance_id");
            entity.Property(e => e.Car_id)
                .HasMaxLength(36)
                .HasColumnName("car_id");
            entity.Property(e => e.cost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cost");
            entity.Property(e => e.description)
                .HasMaxLength(4000)
                .HasColumnName("description");
            entity.Property(e => e.Employee_id)
                .HasMaxLength(36)
                .HasColumnName("employee_id");
            entity.Property(e => e.maintenance_date).HasColumnName("maintenance_date");

            entity.HasOne(d => d.Car).WithMany(p => p.TrMaintenances)
                .HasForeignKey(d => d.Car_id)
                .HasConstraintName("FK_Maintenance_Car");

            entity.HasOne(d => d.Employee).WithMany(p => p.TrMaintenances)
                .HasForeignKey(d => d.Employee_id)
                .HasConstraintName("FK_Maintenance_Employee");
        });

        modelBuilder.Entity<TrPayment>(entity =>
        {
            entity.HasKey(e => e.Payment_id).HasName("PK__TrPaymen__DA638B198BC99183");

            entity.ToTable("TrPayment");

            entity.Property(e => e.Payment_id)
                .HasMaxLength(36)
                .HasColumnName("Payment_id");
            entity.Property(e => e.amount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.payment_date).HasColumnName("payment_date");
            entity.Property(e => e.payment_method)
                .HasMaxLength(100)
                .HasColumnName("payment_method");
            entity.Property(e => e.Rental_id)
                .HasMaxLength(36)
                .HasColumnName("rental_id");

            entity.HasOne(d => d.Rental).WithMany(p => p.TrPayments)
                .HasForeignKey(d => d.Rental_id)
                .HasConstraintName("FK_Payment_Rental");
        });

        modelBuilder.Entity<TrRental>(entity =>
        {
            entity.HasKey(e => e.Rental_id).HasName("PK__TrRental__9D20A03EE14654B6");

            entity.ToTable("TrRental");

            entity.Property(e => e.Rental_id)
                .HasMaxLength(36)
                .HasColumnName("Rental_id");
            entity.Property(e => e.Car_id)
                .HasMaxLength(36)
                .HasColumnName("car_id");
            entity.Property(e => e.Customer_id)
                .HasMaxLength(36)
                .HasColumnName("customer_id");
            entity.Property(e => e.payment_status).HasColumnName("payment_status");
            entity.Property(e => e.rental_date).HasColumnName("rental_date");
            entity.Property(e => e.return_date).HasColumnName("return_date");
            entity.Property(e => e.total_price)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_price");

            entity.HasOne(d => d.Car).WithMany(p => p.TrRentals)
                .HasForeignKey(d => d.Car_id)
                .HasConstraintName("FK_Rental_Car");

            entity.HasOne(d => d.Customer).WithMany(p => p.TrRentals)
                .HasForeignKey(d => d.Customer_id)
                .HasConstraintName("FK_Rental_Customer");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
