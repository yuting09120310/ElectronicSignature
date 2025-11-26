namespace ElectronicSignature.Models;

public class FormInstance
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public int ApplicantUserId { get; set; }
    public int CurrentStageOrder { get; set; }
    public string Status { get; set; } = "Draft";
    public string? FormDataJson { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    
    public virtual Form? Form { get; set; }
    public virtual User? ApplicantUser { get; set; }
    public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; } = new List<ApprovalHistory>();
    public virtual ICollection<FormAttachment> FormAttachments { get; set; } = new List<FormAttachment>();
}
