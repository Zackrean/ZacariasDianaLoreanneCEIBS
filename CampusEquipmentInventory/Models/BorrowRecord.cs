using System.ComponentModel.DataAnnotations;

namespace CampusEquipmentInventory.Models;

public class BorrowRecord
{
    public int Id { get; set; }

    [Required]
    public int BorrowerId { get; set; }

    public Borrower? Borrower { get; set; }

    [Required]
    public int EquipmentId { get; set; }

    public Equipment? Equipment { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;

    public DateTime BorrowDate { get; set; } = DateTime.Now;

    public bool IsReturned { get; set; }

    public DateTime? ReturnDate { get; set; }
}
