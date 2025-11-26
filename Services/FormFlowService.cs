using ElectronicSignature.Data;
using ElectronicSignature.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSignature.Services;

public class FormFlowService
{
    private readonly ApplicationDbContext _context;
    
    public FormFlowService(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<FormInstance> SubmitFormInstanceAsync(FormInstance formInstance)
    {
        formInstance.Status = "Pending";
        formInstance.CurrentStageOrder = 1;
        formInstance.CreatedAt = DateTime.Now;
        formInstance.UpdatedAt = DateTime.Now;
        
        _context.FormInstances.Add(formInstance);
        
        await _context.SaveChangesAsync();
        
        await AddApprovalHistoryAsync(formInstance.Id, 0, formInstance.ApplicantUserId, "Submitted", "表單已提交");
        
        await CheckAndAddJurisdictionUnitApproverAsync(formInstance);
        
        return formInstance;
    }
    
    public async Task<bool> ApproveAsync(int formInstanceId, int approverUserId, string? comment)
    {
        var instance = await _context.FormInstances
            .Include(fi => fi.Form)
            .ThenInclude(f => f.FormStages)
            .FirstOrDefaultAsync(fi => fi.Id == formInstanceId);
            
        if (instance == null) return false;
        
        var stages = instance.Form!.FormStages.OrderBy(s => s.StageOrder).ToList();
        var currentStage = stages.FirstOrDefault(s => s.StageOrder == instance.CurrentStageOrder);
        
        if (currentStage == null) return false;
        
        if (!await IsValidApproverAsync(currentStage, approverUserId))
            return false;
        
        await AddApprovalHistoryAsync(formInstanceId, instance.CurrentStageOrder, approverUserId, "Approved", comment);
        
        if (currentStage.IsFinalStage || instance.CurrentStageOrder >= stages.Max(s => s.StageOrder))
        {
            instance.Status = "Approved";
        }
        else
        {
            instance.CurrentStageOrder++;
        }
        
        instance.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        
        return true;
    }
    
    public async Task<bool> RejectAsync(int formInstanceId, int approverUserId, string? comment)
    {
        var instance = await _context.FormInstances
            .Include(fi => fi.Form)
            .ThenInclude(f => f.FormStages)
            .FirstOrDefaultAsync(fi => fi.Id == formInstanceId);
            
        if (instance == null) return false;
        
        var currentStage = instance.Form!.FormStages
            .FirstOrDefault(s => s.StageOrder == instance.CurrentStageOrder);
            
        if (currentStage == null) return false;
        
        if (!await IsValidApproverAsync(currentStage, approverUserId))
            return false;
        
        await AddApprovalHistoryAsync(formInstanceId, instance.CurrentStageOrder, approverUserId, "Rejected", comment);
        
        instance.Status = "Rejected";
        instance.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        
        return true;
    }
    
    public async Task<bool> ReturnAsync(int formInstanceId, int approverUserId, string? comment)
    {
        var instance = await _context.FormInstances
            .Include(fi => fi.Form)
            .ThenInclude(f => f.FormStages)
            .FirstOrDefaultAsync(fi => fi.Id == formInstanceId);
            
        if (instance == null) return false;
        
        var currentStage = instance.Form!.FormStages
            .FirstOrDefault(s => s.StageOrder == instance.CurrentStageOrder);
            
        if (currentStage == null) return false;
        
        if (!await IsValidApproverAsync(currentStage, approverUserId))
            return false;
        
        await AddApprovalHistoryAsync(formInstanceId, instance.CurrentStageOrder, approverUserId, "Returned", comment);
        
        instance.Status = "Returned";
        instance.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        
        return true;
    }
    
    public async Task<bool> AddSignAsync(int formInstanceId, int requestUserId, int newApproverUserId, string? comment)
    {
        var instance = await _context.FormInstances
            .Include(fi => fi.Form)
            .ThenInclude(f => f.FormStages)
            .FirstOrDefaultAsync(fi => fi.Id == formInstanceId);
            
        if (instance == null) return false;
        
        var stages = instance.Form!.FormStages.OrderBy(s => s.StageOrder).ToList();
        var maxOrder = stages.Max(s => s.StageOrder);
        
        var newStage = new FormStage
        {
            FormId = instance.FormId,
            StageOrder = maxOrder + 1,
            StageName = "加簽",
            ApproverUserId = newApproverUserId,
            IsFinalStage = false
        };
        
        _context.FormStages.Add(newStage);
        
        var finalStages = stages.Where(s => s.IsFinalStage).ToList();
        foreach (var stage in finalStages)
        {
            stage.StageOrder = maxOrder + 2;
        }
        
        await AddApprovalHistoryAsync(formInstanceId, instance.CurrentStageOrder, requestUserId, "AddSign", $"加簽給使用者 ID: {newApproverUserId}. {comment}");
        
        instance.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        
        return true;
    }
    
    public async Task<List<FormInstance>> GetPendingApprovalsAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Id == userId);
            
        if (user == null) return new List<FormInstance>();
        
        var pendingInstances = await _context.FormInstances
            .Include(fi => fi.Form)
            .ThenInclude(f => f.FormStages)
            .Include(fi => fi.ApplicantUser)
            .Where(fi => fi.Status == "Pending")
            .ToListAsync();
        
        var result = new List<FormInstance>();
        
        foreach (var instance in pendingInstances)
        {
            var currentStage = instance.Form!.FormStages
                .FirstOrDefault(s => s.StageOrder == instance.CurrentStageOrder);
                
            if (currentStage != null)
            {
                if (currentStage.ApproverUserId == userId)
                {
                    result.Add(instance);
                }
                else if (currentStage.ApproverDepartmentId != null && 
                         currentStage.ApproverDepartmentId == user.DepartmentId && 
                         user.IsManager)
                {
                    result.Add(instance);
                }
            }
        }
        
        return result;
    }
    
    private async Task<bool> IsValidApproverAsync(FormStage stage, int userId)
    {
        if (stage.ApproverUserId == userId)
            return true;
            
        if (stage.ApproverDepartmentId != null)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId && 
                                         u.DepartmentId == stage.ApproverDepartmentId && 
                                         u.IsManager);
            return user != null;
        }
        
        return false;
    }
    
    private async Task AddApprovalHistoryAsync(int formInstanceId, int stageOrder, int? approverUserId, string action, string? comment)
    {
        var history = new ApprovalHistory
        {
            FormInstanceId = formInstanceId,
            StageOrder = stageOrder,
            ApproverUserId = approverUserId,
            Action = action,
            Comment = comment,
            CreatedAt = DateTime.Now
        };
        
        _context.ApprovalHistory.Add(history);
        await _context.SaveChangesAsync();
    }
    
    private async Task CheckAndAddJurisdictionUnitApproverAsync(FormInstance formInstance)
    {
        var applicant = await _context.Users
            .Include(u => u.Department)
            .ThenInclude(d => d!.JurisdictionUnit)
            .FirstOrDefaultAsync(u => u.Id == formInstance.ApplicantUserId);
            
        if (applicant?.Department?.JurisdictionUnit == null || !applicant.IsManager)
            return;
        
        var jurisdictionUnitId = applicant.Department.JurisdictionUnitId;
        
        var jurisdictionManager = await _context.Users
            .Include(u => u.Department)
            .Where(u => u.Department!.JurisdictionUnitId == jurisdictionUnitId && 
                       u.IsManager && 
                       u.Id != applicant.Id)
            .FirstOrDefaultAsync();
            
        if (jurisdictionManager != null)
        {
            var stages = await _context.FormStages
                .Where(fs => fs.FormId == formInstance.FormId)
                .OrderBy(fs => fs.StageOrder)
                .ToListAsync();
                
            var hasJurisdictionApprover = stages.Any(s => s.ApproverUserId == jurisdictionManager.Id);
            
            if (!hasJurisdictionApprover)
            {
                var maxOrder = stages.Max(s => s.StageOrder);
                
                var newStage = new FormStage
                {
                    FormId = formInstance.FormId,
                    StageOrder = maxOrder + 1,
                    StageName = "管轄單位主管審核",
                    ApproverUserId = jurisdictionManager.Id,
                    IsFinalStage = true
                };
                
                _context.FormStages.Add(newStage);
                
                var oldFinalStages = stages.Where(s => s.IsFinalStage).ToList();
                foreach (var stage in oldFinalStages)
                {
                    stage.IsFinalStage = false;
                }
                
                await _context.SaveChangesAsync();
            }
        }
    }
}
