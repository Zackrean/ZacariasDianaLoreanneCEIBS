using CampusEquipmentInventory.Data;
using CampusEquipmentInventory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CampusEquipmentInventory.Controllers;

public class InventoryController(InventoryDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, string status = "all")
    {
        var query = db.Equipments.Include(e => e.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(e => EF.Functions.Like(e.Name, $"%{term}%") || EF.Functions.Like(e.AssetTag, $"%{term}%"));
        }
        if (categoryId is > 0) query = query.Where(e => e.CategoryId == categoryId);
        query = status switch
        {
            "available" => query.Where(e => e.AvailableStock > 0 && e.IsActive),
            "unavailable" => query.Where(e => e.AvailableStock == 0 || !e.IsActive),
            _ => query
        };
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;
        ViewBag.Status = status;
        ViewBag.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", categoryId);
        ViewBag.TotalItems = await db.Equipments.CountAsync();
        ViewBag.AvailableUnits = await db.Equipments.SumAsync(e => (int?)e.AvailableStock) ?? 0;
        ViewBag.ActiveLoans = await db.BorrowRecords.CountAsync(r => !r.IsReturned);
        return View(await query.OrderBy(e => e.Name).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        var model = new EquipmentFormViewModel();
        await LoadCategories(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EquipmentFormViewModel model)
    {
        if (await db.Equipments.AnyAsync(e => e.AssetTag == model.AssetTag)) ModelState.AddModelError(nameof(model.AssetTag), "That asset tag is already in use.");
        if (!ModelState.IsValid) { await LoadCategories(model); return View(model); }
        db.Equipments.Add(new Equipment { AssetTag = model.AssetTag.Trim(), Name = model.Name.Trim(), Brand = model.Brand.Trim(), Quantity = model.Quantity, AvailableStock = model.Quantity, UnitCost = model.UnitCost, IsActive = model.IsActive, CategoryId = model.CategoryId, DateAdded = DateTime.Today });
        await db.SaveChangesAsync();
        TempData["Success"] = "Equipment added to inventory.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var equipment = await db.Equipments.FindAsync(id);
        if (equipment is null) return NotFound();
        var model = new EquipmentFormViewModel { Id = id, AssetTag = equipment.AssetTag, Name = equipment.Name, Brand = equipment.Brand, Quantity = equipment.Quantity, UnitCost = equipment.UnitCost, IsActive = equipment.IsActive, CategoryId = equipment.CategoryId };
        await LoadCategories(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EquipmentFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        var equipment = await db.Equipments.FindAsync(id);
        if (equipment is null) return NotFound();
        if (await db.Equipments.AnyAsync(e => e.Id != id && e.AssetTag == model.AssetTag)) ModelState.AddModelError(nameof(model.AssetTag), "That asset tag is already in use.");
        var checkedOut = equipment.Quantity - equipment.AvailableStock;
        if (model.Quantity < checkedOut) ModelState.AddModelError(nameof(model.Quantity), $"At least {checkedOut} total units are currently on loan.");
        if (!ModelState.IsValid) { await LoadCategories(model); return View(model); }
        equipment.AssetTag = model.AssetTag.Trim(); equipment.Name = model.Name.Trim(); equipment.Brand = model.Brand.Trim();
        equipment.AvailableStock = model.Quantity - checkedOut; equipment.Quantity = model.Quantity;
        equipment.UnitCost = model.UnitCost; equipment.IsActive = model.IsActive; equipment.CategoryId = model.CategoryId;
        await db.SaveChangesAsync();
        TempData["Success"] = "Equipment details updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var equipment = await db.Equipments.Include(e => e.BorrowRecords).SingleOrDefaultAsync(e => e.Id == id);
        if (equipment is null) return NotFound();
        if (equipment.BorrowRecords.Count > 0) TempData["Error"] = "Equipment with borrowing history cannot be deleted. Mark it inactive instead.";
        else { db.Equipments.Remove(equipment); await db.SaveChangesAsync(); TempData["Success"] = "Equipment removed."; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrow(BorrowFormViewModel model)
    {
        if (!ModelState.IsValid) { TempData["Error"] = "Enter a valid borrower and quantity."; return RedirectToAction(nameof(Index)); }
        await using var transaction = await db.Database.BeginTransactionAsync();
        var borrower = await db.Borrowers.SingleOrDefaultAsync(b => b.StudentNumber == model.StudentNumber.Trim());
        if (borrower is null)
        {
            borrower = new Borrower { StudentNumber = model.StudentNumber.Trim(), FullName = model.BorrowerName.Trim() };
            db.Borrowers.Add(borrower);
            await db.SaveChangesAsync();
        }
        else if (!string.Equals(borrower.FullName, model.BorrowerName.Trim(), StringComparison.OrdinalIgnoreCase))
        { TempData["Error"] = "That student number belongs to a different borrower name."; return RedirectToAction(nameof(Index)); }
        var changed = await db.Equipments.Where(e => e.Id == model.EquipmentId && e.IsActive && e.AvailableStock >= model.Quantity)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.AvailableStock, e => e.AvailableStock - model.Quantity));
        if (changed == 0) { TempData["Error"] = "That item is inactive or has insufficient available stock."; return RedirectToAction(nameof(Index)); }
        db.BorrowRecords.Add(new BorrowRecord { EquipmentId = model.EquipmentId, BorrowerId = borrower.Id, Quantity = model.Quantity, BorrowDate = DateTime.Now });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = "Borrowing recorded and available stock updated.";
        return RedirectToAction("Index", "Borrowing");
    }

    private async Task LoadCategories(EquipmentFormViewModel model) => model.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", model.CategoryId);
}
