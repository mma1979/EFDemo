using EfDemo.DataAcces.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;  

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfDemo.DataAcces;

public class AppDbContext : DbContext
{


    public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
    {
        
    }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=127.0.0.1;Initial Catalog=demo1-db;TrustServerCertificate=True;User ID=sa; Password=Abc@1234;");
    }

    public virtual DbSet<City> Cities { get; set; }
    public virtual DbSet<Customer> Customers { get; set; }
    public virtual DbSet<Order> Orders { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable("Cities", "dbo");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);

            entity.Property(e => e.Name).HasDefaultValue("New City");

           // relation
            
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers", "dbo");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);


            entity.HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            //entity.HasOne(e => e.Customer)
            //.WithMany(c => c.Orders)
            //.HasForeignKey(o => o.CustomerId)
            //.OnDelete(DeleteBehavior.Cascade);

            entity.ToTable("Orders", "dbo");
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.CustomerId);
        });
    }
}
