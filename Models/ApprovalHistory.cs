namespace ElectronicSignature.Models;

public class ApprovalHistory
{
    public int Id { get; set; }
    public int FormInstanceId { get; set; }
    public int StageOrder { get; set; }
    public int? ApproverUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public virtual FormInstance? FormInstance { get; set; }
    public virtual User? ApproverUser { get; set; }
}
