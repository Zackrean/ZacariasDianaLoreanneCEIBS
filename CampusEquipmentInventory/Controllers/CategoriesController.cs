using CampusEquipmentInventory.Data;
using CampusEquipmentInventory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEquipmentInventory.Controllers;

public class CategoriesController(InventoryDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categories.Include(c => c.Equipments).OrderBy(c => c.Name).ToListAsync());

    public IActionResult Create() => View(new CategoryFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (await db.Categories.AnyAsync(c => c.Name == model.Name.Trim())) ModelState.AddModelError(nameof(model.Name), "That category already exists.");
        if (!ModelState.IsValid) return View(model);
        db.Categories.Add(new Category { Name = model.Name.Trim() });
        await db.SaveChangesAsync();
        TempData["Success"] = "Category added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : View(new CategoryFormViewModel { Id = category.Id, Name = category.Name });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!await db.Categories.AnyAsync(c => c.Id == id)) return NotFound();
        if (await db.Categories.AnyAsync(c => c.Id != id && c.Name == model.Name.Trim())) ModelState.AddModelError(nameof(model.Name), "That category already exists.");
        if (!ModelState.IsValid) return View(model);
        var category = await db.Categories.FindAsync(id);
        category!.Name = model.Name.Trim();
        await db.SaveChangesAsync();
        TempData["Success"] = "Category updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.Include(c => c.Equipments).SingleOrDefaultAsync(c => c.Id == id);
        if (category is null) return NotFound();
        if (category.Equipments.Count != 0) TempData["Error"] = "A category with equipment assigned cannot be deleted.";
        else { db.Categories.Remove(category); await db.SaveChangesAsync(); TempData["Success"] = "Category deleted."; }
        return RedirectToAction(nameof(Index));
    }
}
