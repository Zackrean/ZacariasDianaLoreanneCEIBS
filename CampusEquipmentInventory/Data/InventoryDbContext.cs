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
        modelBuilder.Entity<Borrower>().HasIndex(b => b.StudentNumber).IsUnique();
        modelBuilder.Entity<Equipment>().Property(e => e.UnitCost).HasPrecision(10, 2);
        modelBuilder.Entity<BorrowRecord>().HasOne(r => r.Borrower).WithMany(b => b.BorrowRecords).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<BorrowRecord>().HasOne(r => r.Equipment).WithMany(e => e.BorrowRecords).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Audio Visual" },
            new Category { Id = 2, Name = "Computers" },
            new Category { Id = 3, Name = "Sports" },
            new Category { Id = 4, Name = "Laboratory" });
        modelBuilder.Entity<Borrower>().HasData(
            new Borrower { Id = 1, FullName = "Alex Morgan", StudentNumber = "2024-0101" },
            new Borrower { Id = 2, FullName = "Jamie Rivera", StudentNumber = "2024-0188" });
        modelBuilder.Entity<Equipment>().HasData(
            new Equipment { Id = 1, AssetTag = "AV-001", Name = "Wireless Projector", Brand = "Epson", Quantity = 4, AvailableStock = 4, UnitCost = 32999, IsActive = true, DateAdded = new DateTime(2025, 1, 15), CategoryId = 1 },
            new Equipment { Id = 2, AssetTag = "IT-014", Name = "Laptop", Brand = "Lenovo", Quantity = 12, AvailableStock = 12, UnitCost = 45999, IsActive = true, DateAdded = new DateTime(2025, 2, 3), CategoryId = 2 },
            new Equipment { Id = 3, AssetTag = "SP-008", Name = "Volleyball", Brand = "Molten", Quantity = 8, AvailableStock = 8, UnitCost = 1299, IsActive = true, DateAdded = new DateTime(2025, 3, 10), CategoryId = 3 });
    }
}
