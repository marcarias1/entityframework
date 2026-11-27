using Microsoft.EntityFrameworkCore;
using RefugiAnimalsMarcArias.Models;

namespace RefugiAnimalsMarcArias.Data;

public class RefugiContext : DbContext
{
    public RefugiContext() { }

    public DbSet<Animal> Animal { get; set; }
    public DbSet<Xip> Xip { get; set; }
    public DbSet<Adoptant> Adoptant { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=RefugiAnimals.db")
                          .UseLazyLoadingProxies();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>()
            .Property(animal => animal.Especie)
            .HasConversion<string>();

        modelBuilder.Entity<Animal>()
            .HasOne(animal => animal.Xip)
            .WithOne(xip => xip.Animal)
            .HasForeignKey<Animal>("XipID")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Animal>().
            HasOne(animal => animal.adoptant).
            WithMany(adoptant => adoptant.Animals)
            .HasForeignKey("AdoptantID")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}