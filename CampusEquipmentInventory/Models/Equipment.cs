using System.ComponentModel.DataAnnotations;

namespace CampusEquipmentInventory.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string AssetTag { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Brand { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;

    [Range(0, int.MaxValue)]
    public int AvailableStock { get; set; } = 1;

    [Range(typeof(decimal), "0", "9999999")]
    public decimal UnitCost { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime DateAdded { get; set; } = DateTime.Today;

    [Required]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
}
