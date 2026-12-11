using System.ComponentModel.DataAnnotations;

namespace CampusEquipmentInventory.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Equipment> Equipments { get; set; } = new List<Equipment>();
}
