using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CampusEquipmentInventory.Models;

public class EquipmentFormViewModel
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string AssetTag { get; set; } = string.Empty;
    [Required, StringLength(100)] public string ItemName { get; set; } = string.Empty;
    [Required, StringLength(60)] public string Brand { get; set; } = string.Empty;
    [Range(0, 500000)] public decimal UnitCost { get; set; }
    [Range(1, 500)] public int TotalQuantity { get; set; } = 1;
    [DataType(DataType.Date)] public DateTime DateAcquired { get; set; } = DateTime.Today;
    public bool IsOperational { get; set; } = true;
    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")] public int CategoryId { get; set; }
    public IEnumerable<SelectListItem> Categories { get; set; } = [];
}

public class BorrowFormViewModel
{
    [Range(1, int.MaxValue)] public int EquipmentId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
    [Required, StringLength(100)] public string BorrowerName { get; set; } = string.Empty;
    [Required] public string IdNumber { get; set; } = string.Empty;
}

public class CategoryFormViewModel
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = string.Empty;
}
