using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ElectronicSignature.Data;
using ElectronicSignature.Models;
using ElectronicSignature.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSignature.Controllers;

[Authorize(Roles = "Admin")]
public class DepartmentController : Controller
{
    private readonly ApplicationDbContext _context;
    
    public DepartmentController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IActionResult> Index()
    {
        var departments = await _context.Departments
            .Include(d => d.JurisdictionUnit)
            .ToListAsync();
            
        return View(departments);
    }
    
    public async Task<IActionResult> Create()
    {
        ViewBag.JurisdictionUnits = await _context.JurisdictionUnits.ToListAsync();
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(DepartmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.JurisdictionUnits = await _context.JurisdictionUnits.ToListAsync();
            return View(model);
        }
        
        var department = new Department
        {
            Name = model.Name,
            JurisdictionUnitId = model.JurisdictionUnitId
        };
        
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
        
        return RedirectToAction(nameof(Index));
    }
    
    public async Task<IActionResult> Edit(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
            return NotFound();
        
        ViewBag.JurisdictionUnits = await _context.JurisdictionUnits.ToListAsync();
        
        var model = new DepartmentViewModel
        {
            Id = department.Id,
            Name = department.Name,
            JurisdictionUnitId = department.JurisdictionUnitId
        };
        
        return View(model);
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(DepartmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.JurisdictionUnits = await _context.JurisdictionUnits.ToListAsync();
            return View(model);
        }
        
        var department = await _context.Departments.FindAsync(model.Id);
        if (department == null)
            return NotFound();
        
        department.Name = model.Name;
        department.JurisdictionUnitId = model.JurisdictionUnitId;
        
        await _context.SaveChangesAsync();
        
        return RedirectToAction(nameof(Index));
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
            return Json(new { success = false, message = "部門不存在" });
        
        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
        
        return Json(new { success = true });
    }
}
