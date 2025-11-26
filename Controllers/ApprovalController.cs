using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ElectronicSignature.Data;
using ElectronicSignature.ViewModels;
using ElectronicSignature.Services;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSignature.Controllers;

[Authorize]
public class ApprovalController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly FormFlowService _flowService;
    
    public ApprovalController(ApplicationDbContext context, FormFlowService flowService)
    {
        _context = context;
        _flowService = flowService;
    }
    
    public async Task<IActionResult> Pending()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        
        var pendingForms = await _flowService.GetPendingApprovalsAsync(userId);
        
        return View(pendingForms);
    }
    
    [HttpPost]
    public async Task<IActionResult> ProcessApproval([FromBody] ApprovalActionViewModel model)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            bool result = model.Action.ToLower() switch
            {
                "approve" => await _flowService.ApproveAsync(model.FormInstanceId, userId, model.Comment),
                "reject" => await _flowService.RejectAsync(model.FormInstanceId, userId, model.Comment),
                "return" => await _flowService.ReturnAsync(model.FormInstanceId, userId, model.Comment),
                "addsign" => model.NewApproverUserId.HasValue 
                    ? await _flowService.AddSignAsync(model.FormInstanceId, userId, model.NewApproverUserId.Value, model.Comment)
                    : false,
                _ => false
            };
            
            if (result)
                return Json(new { success = true });
            else
                return Json(new { success = false, message = "操作失敗，請檢查權限或資料" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    
    [HttpGet]
    public async Task<IActionResult> GetPendingCount()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var pendingForms = await _flowService.GetPendingApprovalsAsync(userId);
        return Json(new { count = pendingForms.Count });
    }
}
