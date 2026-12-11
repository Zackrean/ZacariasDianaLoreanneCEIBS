using CampusEquipmentInventory.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusEquipmentInventory.Data;

public class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<Equipment> Equipments => Set<Equipment>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Equipment>().HasIndex(e => e.AssetTag).IsUnique();
        modelBuilder.Entity<Borrower>().HasIndex(b => b.IdNumber).IsUnique();
        modelBuilder.Entity<Equipment>().Property(e => e.UnitCost).HasPrecision(10, 2);
        modelBuilder.Entity<BorrowRecord>().HasOne(r => r.Borrower).WithMany(b => b.BorrowRecords).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<BorrowRecord>().HasOne(r => r.Equipment).WithMany(e => e.BorrowRecords).OnDelete(DeleteBehavior.Restrict);
    }
}
