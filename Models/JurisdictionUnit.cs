namespace ElectronicSignature.Models;

public class JurisdictionUnit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
}
