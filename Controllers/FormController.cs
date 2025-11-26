using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ElectronicSignature.Data;
using ElectronicSignature.Models;
using ElectronicSignature.ViewModels;
using ElectronicSignature.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ElectronicSignature.Controllers;

[Authorize]
public class FormController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly FormFlowService _flowService;
    private readonly IWebHostEnvironment _env;
    
    public FormController(ApplicationDbContext context, FormFlowService flowService, IWebHostEnvironment env)
    {
        _context = context;
        _flowService = flowService;
        _env = env;
    }
    
    public async Task<IActionResult> SelectForm()
    {
        var forms = await _context.Forms
            .OrderBy(f => f.Name)
            .ToListAsync();
            
        return View(forms);
    }
    
    public async Task<IActionResult> Create(int formId)
    {
        var form = await _context.Forms
            .Include(f => f.FormStages)
            .FirstOrDefaultAsync(f => f.Id == formId);
            
        if (form == null)
            return NotFound();
        
        ViewBag.Form = form;
        ViewBag.Schema = string.IsNullOrEmpty(form.JsonSchema) 
            ? new FormSchema() 
            : JsonSerializer.Deserialize<FormSchema>(form.JsonSchema);
            
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] FormInstanceViewModel model)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            var formInstance = new FormInstance
            {
                FormId = model.FormId,
                ApplicantUserId = userId,
                FormDataJson = JsonSerializer.Serialize(model.FormData),
                Status = "Draft"
            };
            
            await _flowService.SubmitFormInstanceAsync(formInstance);
            
            return Json(new { success = true, instanceId = formInstance.Id });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    
    public async Task<IActionResult> MyForms()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        
        var instances = await _context.FormInstances
            .Include(fi => fi.Form)
            .Include(fi => fi.ApplicantUser)
            .Where(fi => fi.ApplicantUserId == userId)
            .OrderByDescending(fi => fi.CreatedAt)
            .ToListAsync();
            
        return View(instances);
    }
    
    public async Task<IActionResult> Details(int id)
    {
        var instance = await _context.FormInstances
            .Include(fi => fi.Form)
            .ThenInclude(f => f.FormStages)
            .ThenInclude(fs => fs.ApproverUser)
            .Include(fi => fi.Form)
            .ThenInclude(f => f.FormStages)
            .ThenInclude(fs => fs.ApproverDepartment)
            .Include(fi => fi.ApplicantUser)
            .Include(fi => fi.ApprovalHistories)
            .ThenInclude(ah => ah.ApproverUser)
            .Include(fi => fi.FormAttachments)
            .FirstOrDefaultAsync(fi => fi.Id == id);
            
        if (instance == null)
            return NotFound();
        
        ViewBag.FormData = string.IsNullOrEmpty(instance.FormDataJson) 
            ? new Dictionary<string, object>() 
            : JsonSerializer.Deserialize<Dictionary<string, object>>(instance.FormDataJson);
            
        ViewBag.Schema = string.IsNullOrEmpty(instance.Form?.JsonSchema) 
            ? new FormSchema() 
            : JsonSerializer.Deserialize<FormSchema>(instance.Form.JsonSchema);
            
        return View(instance);
    }
    
    [HttpPost]
    public async Task<IActionResult> UploadAttachment(int instanceId, IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "請選擇檔案" });
            
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);
            
            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            
            var attachment = new FormAttachment
            {
                FormInstanceId = instanceId,
                FileName = file.FileName,
                FilePath = $"/uploads/{uniqueFileName}",
                UploadedByUserId = userId
            };
            
            _context.FormAttachments.Add(attachment);
            await _context.SaveChangesAsync();
            
            return Json(new { success = true, attachmentId = attachment.Id });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}
