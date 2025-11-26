namespace ElectronicSignature.Models;

public class FormStage
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public int StageOrder { get; set; }
    public string? StageName { get; set; }
    public int? ApproverDepartmentId { get; set; }
    public int? ApproverUserId { get; set; }
    public bool IsFinalStage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public virtual Form? Form { get; set; }
    public virtual Department? ApproverDepartment { get; set; }
    public virtual User? ApproverUser { get; set; }
}
