namespace ElectronicSignature.Models;

public class Form
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? JsonSchema { get; set; }
    public int? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public virtual User? CreatedByUser { get; set; }
    public virtual ICollection<FormStage> FormStages { get; set; } = new List<FormStage>();
    public virtual ICollection<FormInstance> FormInstances { get; set; } = new List<FormInstance>();
}
