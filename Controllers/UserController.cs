using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ElectronicSignature.Data;
using ElectronicSignature.Models;
using ElectronicSignature.ViewModels;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace ElectronicSignature.Controllers;

[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly ApplicationDbContext _context;
    
    public UserController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IActionResult> Index()
    {
        var users = await _context.Users
            .Include(u => u.Department)
            .ToListAsync();
            
        return View(users);
    }
    
    public async Task<IActionResult> Create()
    {
        ViewBag.Departments = await _context.Departments.ToListAsync();
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(UserManagementViewModel model)
    {
        if (!ModelState.IsValid || string.IsNullOrEmpty(model.Password))
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }
        
        var user = new User
        {
            UserName = model.UserName,
            DisplayName = model.DisplayName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            DepartmentId = model.DepartmentId,
            IsManager = model.IsManager,
            Role = model.Role,
            Email = model.Email
        };
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        return RedirectToAction(nameof(Index));
    }
    
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return NotFound();
        
        ViewBag.Departments = await _context.Departments.ToListAsync();
        
        var model = new UserManagementViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            DisplayName = user.DisplayName,
            DepartmentId = user.DepartmentId,
            IsManager = user.IsManager,
            Role = user.Role,
            Email = user.Email
        };
        
        return View(model);
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(UserManagementViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }
        
        var user = await _context.Users.FindAsync(model.Id);
        if (user == null)
            return NotFound();
        
        user.UserName = model.UserName;
        user.DisplayName = model.DisplayName;
        user.DepartmentId = model.DepartmentId;
        user.IsManager = model.IsManager;
        user.Role = model.Role;
        user.Email = model.Email;
        
        if (!string.IsNullOrEmpty(model.Password))
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
        }
        
        await _context.SaveChangesAsync();
        
        return RedirectToAction(nameof(Index));
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return Json(new { success = false, message = "使用者不存在" });
        
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        
        return Json(new { success = true });
    }
    
    public async Task<IActionResult> Profile()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var user = await _context.Users
            .Include(u => u.Department)
            .ThenInclude(d => d!.JurisdictionUnit)
            .FirstOrDefaultAsync(u => u.Id == userId);
            
        if (user == null)
            return NotFound();
        
        var manager = user.DepartmentId.HasValue 
            ? await _context.Users
                .FirstOrDefaultAsync(u => u.DepartmentId == user.DepartmentId && u.IsManager && u.Id != userId)
            : null;
        
        ViewBag.Manager = manager;
        
        return View(user);
    }
}
