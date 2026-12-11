using CampusEquipmentInventory.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEquipmentInventory.Controllers;

public class BorrowingController(InventoryDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, string status = "active")
    {
        var query = db.BorrowRecords.Include(r => r.Borrower).Include(r => r.Equipment).AsQueryable();
        if (status == "active") query = query.Where(r => !r.IsReturned);
        if (status == "returned") query = query.Where(r => r.IsReturned);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(r => EF.Functions.Like(r.Borrower!.FullName, $"%{term}%") || EF.Functions.Like(r.Borrower.IdNumber, $"%{term}%") || EF.Functions.Like(r.Equipment!.ItemName, $"%{term}%"));
        }
        ViewBag.Search = search; ViewBag.Status = status;
        return View(await query.OrderByDescending(r => r.BorrowDate).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var record = await db.BorrowRecords.SingleOrDefaultAsync(r => r.Id == id);
        if (record is null) return NotFound();
        if (record.IsReturned) { TempData["Error"] = "This borrowing record was already returned."; return RedirectToAction(nameof(Index)); }
        var changed = await db.Equipments.Where(e => e.Id == record.EquipmentId && e.AvailableStock + record.Quantity <= e.TotalQuantity)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.AvailableStock, e => e.AvailableStock + record.Quantity));
        if (changed == 0) { TempData["Error"] = "Stock could not be restored; please review the equipment quantities."; return RedirectToAction(nameof(Index)); }
        record.IsReturned = true; record.ReturnDate = DateTime.Now;
        await db.SaveChangesAsync(); await transaction.CommitAsync();
        TempData["Success"] = "Return recorded and available stock restored.";
        return RedirectToAction(nameof(Index));
    }
}
