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
            query = query.Where(e => EF.Functions.Like(e.ItemName, $"%{term}%") || EF.Functions.Like(e.AssetTag, $"%{term}%"));
        }
        if (categoryId is > 0) query = query.Where(e => e.CategoryId == categoryId);
        query = status switch
        {
            "available" => query.Where(e => e.AvailableStock > 0 && e.IsOperational),
            "unavailable" => query.Where(e => e.AvailableStock == 0 || !e.IsOperational),
            _ => query
        };
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;
        ViewBag.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", categoryId);
        ViewBag.TotalItems = await db.Equipments.CountAsync();
        ViewBag.AvailableUnits = await db.Equipments.SumAsync(e => (int?)e.AvailableStock) ?? 0;
        ViewBag.ActiveLoans = await db.BorrowRecords.CountAsync(r => !r.IsReturned);
        return View(await query.OrderBy(e => e.ItemName).ToListAsync());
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
        if (await db.Equipments.AnyAsync(e => e.AssetTag == model.AssetTag.Trim())) ModelState.AddModelError(nameof(model.AssetTag), "That asset tag is already in use.");
        if (!await db.Categories.AnyAsync(c => c.Id == model.CategoryId)) ModelState.AddModelError(nameof(model.CategoryId), "Choose an existing category.");
        if (!ModelState.IsValid) { await LoadCategories(model); return View(model); }
        db.Equipments.Add(new Equipment { AssetTag = model.AssetTag.Trim(), ItemName = model.ItemName.Trim(), Brand = model.Brand.Trim(), TotalQuantity = model.TotalQuantity, AvailableStock = model.TotalQuantity, UnitCost = model.UnitCost, IsOperational = model.IsOperational, CategoryId = model.CategoryId, DateAcquired = model.DateAcquired });
        await db.SaveChangesAsync();
        TempData["Success"] = "Equipment added to inventory.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var equipment = await db.Equipments.FindAsync(id);
        if (equipment is null) return NotFound();
        var model = new EquipmentFormViewModel { Id = id, AssetTag = equipment.AssetTag, ItemName = equipment.ItemName, Brand = equipment.Brand, TotalQuantity = equipment.TotalQuantity, UnitCost = equipment.UnitCost, IsOperational = equipment.IsOperational, CategoryId = equipment.CategoryId, DateAcquired = equipment.DateAcquired };
        await LoadCategories(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EquipmentFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        var equipment = await db.Equipments.FindAsync(id);
        if (equipment is null) return NotFound();
        if (await db.Equipments.AnyAsync(e => e.Id != id && e.AssetTag == model.AssetTag.Trim())) ModelState.AddModelError(nameof(model.AssetTag), "That asset tag is already in use.");
        if (!await db.Categories.AnyAsync(c => c.Id == model.CategoryId)) ModelState.AddModelError(nameof(model.CategoryId), "Choose an existing category.");
        var checkedOut = equipment.TotalQuantity - equipment.AvailableStock;
        if (model.TotalQuantity < checkedOut) ModelState.AddModelError(nameof(model.TotalQuantity), $"At least {checkedOut} total units are currently on loan.");
        if (!ModelState.IsValid) { await LoadCategories(model); return View(model); }
        equipment.AssetTag = model.AssetTag.Trim(); equipment.ItemName = model.ItemName.Trim(); equipment.Brand = model.Brand.Trim();
        equipment.AvailableStock = model.TotalQuantity - checkedOut; equipment.TotalQuantity = model.TotalQuantity;
        equipment.UnitCost = model.UnitCost; equipment.IsOperational = model.IsOperational; equipment.CategoryId = model.CategoryId; equipment.DateAcquired = model.DateAcquired;
        await db.SaveChangesAsync();
        TempData["Success"] = "Equipment details updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var equipment = await db.Equipments.Include(e => e.BorrowRecords).SingleOrDefaultAsync(e => e.Id == id);
        if (equipment is null) return NotFound();
        if (equipment.BorrowRecords.Count > 0) TempData["Error"] = "Equipment with borrowing history cannot be deleted. Mark it as under repair instead.";
        else { db.Equipments.Remove(equipment); await db.SaveChangesAsync(); TempData["Success"] = "Equipment removed."; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrow(BorrowFormViewModel model)
    {
        if (!ModelState.IsValid) { TempData["Error"] = "Enter a valid borrower and quantity."; return RedirectToAction(nameof(Index)); }
        await using var transaction = await db.Database.BeginTransactionAsync();
        var idNumber = model.IdNumber.Trim();
        var borrower = await db.Borrowers.SingleOrDefaultAsync(b => b.IdNumber == idNumber);
        if (borrower is null)
        {
            borrower = new Borrower { IdNumber = idNumber, FullName = model.BorrowerName.Trim() };
            db.Borrowers.Add(borrower);
            await db.SaveChangesAsync();
        }
        else if (!string.Equals(borrower.FullName, model.BorrowerName.Trim(), StringComparison.OrdinalIgnoreCase))
        { TempData["Error"] = "That ID number belongs to a different borrower name."; return RedirectToAction(nameof(Index)); }
        var changed = await db.Equipments.Where(e => e.Id == model.EquipmentId && e.IsOperational && e.AvailableStock >= model.Quantity)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.AvailableStock, e => e.AvailableStock - model.Quantity));
        if (changed == 0) { TempData["Error"] = "That item is under repair or has insufficient available stock."; return RedirectToAction(nameof(Index)); }
        db.BorrowRecords.Add(new BorrowRecord { EquipmentId = model.EquipmentId, BorrowerId = borrower.Id, Quantity = model.Quantity, BorrowDate = DateTime.Now });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = "Borrowing recorded and available stock updated.";
        return RedirectToAction("Index", "Borrowing");
    }

    private async Task LoadCategories(EquipmentFormViewModel model) => model.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", model.CategoryId);
}
