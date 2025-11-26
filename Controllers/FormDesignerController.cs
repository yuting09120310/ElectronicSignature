using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ElectronicSignature.Data;
using ElectronicSignature.Models;
using ElectronicSignature.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ElectronicSignature.Controllers;

[Authorize(Roles = "Admin")]
public class FormDesignerController : Controller
{
    private readonly ApplicationDbContext _context;
    
    public FormDesignerController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IActionResult> Index()
    {
        var forms = await _context.Forms
            .Include(f => f.CreatedByUser)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
            
        return View(forms);
    }
    
    public async Task<IActionResult> Create()
    {
        ViewBag.Departments = await _context.Departments.ToListAsync();
        ViewBag.Users = await _context.Users.ToListAsync();
        return View();
    }
    
    public async Task<IActionResult> Edit(int id)
    {
        var form = await _context.Forms
            .Include(f => f.FormStages)
            .FirstOrDefaultAsync(f => f.Id == id);
            
        if (form == null)
            return NotFound();
        
        ViewBag.Departments = await _context.Departments.ToListAsync();
        ViewBag.Users = await _context.Users.ToListAsync();
        
        var viewModel = new FormDesignerViewModel
        {
            FormId = form.Id,
            FormName = form.Name,
            Description = form.Description,
            Schema = string.IsNullOrEmpty(form.JsonSchema) 
                ? new FormSchema() 
                : JsonSerializer.Deserialize<FormSchema>(form.JsonSchema) ?? new FormSchema(),
            Stages = form.FormStages.Select(s => new FormStageViewModel
            {
                Id = s.Id,
                StageOrder = s.StageOrder,
                StageName = s.StageName,
                ApproverDepartmentId = s.ApproverDepartmentId,
                ApproverUserId = s.ApproverUserId,
                IsFinalStage = s.IsFinalStage
            }).OrderBy(s => s.StageOrder).ToList()
        };
        
        return View("Create", viewModel);
    }
    
    [HttpPost]
    public async Task<IActionResult> Save([FromBody] FormDesignerViewModel model)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            Form form;
            if (model.FormId.HasValue)
            {
                form = await _context.Forms
                    .Include(f => f.FormStages)
                    .FirstOrDefaultAsync(f => f.Id == model.FormId.Value);
                    
                if (form == null)
                    return Json(new { success = false, message = "表單不存在" });
                
                form.Name = model.FormName;
                form.Description = model.Description;
                form.JsonSchema = JsonSerializer.Serialize(model.Schema);
                
                _context.FormStages.RemoveRange(form.FormStages);
            }
            else
            {
                form = new Form
                {
                    Name = model.FormName,
                    Description = model.Description,
                    JsonSchema = JsonSerializer.Serialize(model.Schema),
                    CreatedByUserId = userId
                };
                _context.Forms.Add(form);
            }
            
            await _context.SaveChangesAsync();
            
            foreach (var stageModel in model.Stages)
            {
                var stage = new FormStage
                {
                    FormId = form.Id,
                    StageOrder = stageModel.StageOrder,
                    StageName = stageModel.StageName,
                    ApproverDepartmentId = stageModel.ApproverDepartmentId,
                    ApproverUserId = stageModel.ApproverUserId,
                    IsFinalStage = stageModel.IsFinalStage
                };
                _context.FormStages.Add(stage);
            }
            
            await _context.SaveChangesAsync();
            
            return Json(new { success = true, formId = form.Id });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var form = await _context.Forms.FindAsync(id);
        if (form == null)
            return Json(new { success = false, message = "表單不存在" });
        
        _context.Forms.Remove(form);
        await _context.SaveChangesAsync();
        
        return Json(new { success = true });
    }
    
    [HttpGet]
    public async Task<IActionResult> GetSchema(int id)
    {
        var form = await _context.Forms.FindAsync(id);
        if (form == null || string.IsNullOrEmpty(form.JsonSchema))
            return Json(new FormSchema());
        
        var schema = JsonSerializer.Deserialize<FormSchema>(form.JsonSchema);
        return Json(schema);
    }
}
