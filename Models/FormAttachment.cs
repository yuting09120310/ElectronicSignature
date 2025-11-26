namespace ElectronicSignature.Models;

public class FormAttachment
{
    public int Id { get; set; }
    public int FormInstanceId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public int? UploadedByUserId { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.Now;
    
    public virtual FormInstance? FormInstance { get; set; }
    public virtual User? UploadedByUser { get; set; }
}
