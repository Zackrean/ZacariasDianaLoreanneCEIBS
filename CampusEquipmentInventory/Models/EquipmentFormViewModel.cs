using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CampusEquipmentInventory.Models;

public class EquipmentFormViewModel
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string AssetTag { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Brand { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
    [Range(0, 9999999)] public decimal UnitCost { get; set; }
    public bool IsActive { get; set; } = true;
    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")] public int CategoryId { get; set; }
    public IEnumerable<SelectListItem> Categories { get; set; } = [];
}

public class BorrowFormViewModel
{
    [Range(1, int.MaxValue)] public int EquipmentId { get; set; }
    [Range(1, int.MaxValue)] public int BorrowerId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
    [Required, StringLength(100)] public string BorrowerName { get; set; } = string.Empty;
    [Required, StringLength(30)] public string StudentNumber { get; set; } = string.Empty;
}
